using AspNetCoreTodo.Models;
using AspNetCoreTodo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCoreTodo.Controllers
{
    [Authorize]
    public class TodoController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        // Campo privado que almacena la referencia al servicio
        // "ITodoItemService" : se usa la INTERFAZ como tipo (no la clase concreta)
        // "_todoItemService" : el guion bajo "_" es convención para campos privados
        private readonly ITodoItemService _todoItemService;

        // Constructor del controlador TodoController
        // ASP.NET Core llama a este automáticamente cuando se necesita el controlador
        // "ITodoItemService todoItemService" : parámetro que ASP.NET Core inyecta solo
        // gracias al sistema de Inyección de Dependencias (DI)
        private readonly ILogger<TodoController> _logger;

        public TodoController(ITodoItemService todoItemService, UserManager<ApplicationUser> userManager, ILogger<TodoController> logger)
        {
            _todoItemService = todoItemService;
            _userManager = userManager;
            _logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var items = await _todoItemService
                .GetIncompleteItemsAsync(currentUser);

            var model = new TodoViewModel()
            {
                Items = items
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(TodoItem newItem)
        {
            if (!ModelState.IsValid)
            {
                // Log validation errors to help debugging
                foreach (var kv in ModelState)
                {
                    var key = kv.Key;
                    var errors = kv.Value.Errors.Select(e => e.ErrorMessage).ToArray();
                    if (errors.Length > 0)
                    {
                        _logger.LogWarning("ModelState error on {Key}: {Errors}", key, string.Join("; ", errors));
                    }
                }

                // Return the Index view with current items so validation messages are visible
                var current = await _userManager.GetUserAsync(User);
                if (current == null) return Challenge();
                var items = await _todoItemService.GetIncompleteItemsAsync(current);
                var model = new TodoViewModel() { Items = items };
                return View("Index", model);
            }
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();
            var successful = await _todoItemService.AddItemAsync(newItem, currentUser);
            if (!successful)
            {
                _logger.LogWarning("AddItemAsync returned false for user {UserId}", currentUser?.Id);
                return BadRequest("Could not add item.");
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkDone(Guid id)
        {
            if (id == Guid.Empty)
            {
                return RedirectToAction("Index");
            }
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();
            var successful = await _todoItemService
            .MarkDoneAsync(id, currentUser);
            if (!successful)
            {
                return BadRequest("Could not mark item as done.");
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(TodoItem item)
        {
            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser == null)
            {
                return Challenge();
            }

            await _todoItemService.UpdateItemAsync(item, currentUser);

            return RedirectToAction("Index");
        }

    }
}