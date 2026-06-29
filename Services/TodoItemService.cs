using System;
using System.Linq;
using System.Threading.Tasks;
using AspNetCoreTodo.Data;
using AspNetCoreTodo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AspNetCoreTodo.Services
{
    public class TodoItemService : ITodoItemService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TodoItemService> _logger;

        public TodoItemService(ApplicationDbContext context, ILogger<TodoItemService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<TodoItem[]> GetIncompleteItemsAsync(ApplicationUser user)
        {
            return await _context.Items
                .Where(x => x.IsDone == false && x.UserId == user.Id)
                .ToArrayAsync();
        }

        public async Task<bool> AddItemAsync(TodoItem newItem, ApplicationUser user)
        {
            newItem.Id = Guid.NewGuid();
            newItem.IsDone = false;
            newItem.UserId = user.Id;
            _context.Items.Add(newItem);
            try
            {
                var saveResult = await _context.SaveChangesAsync();
                return saveResult > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving new TodoItem for user {UserId}", user?.Id);
                return false;
            }
        }
        public async Task<bool> MarkDoneAsync(Guid id, ApplicationUser user)
        {
            // Busca el item en la BD cuyo Id coincida con el id recibido
            var item = await _context.Items
                .Where(x => x.Id == id && x.UserId == user.Id)
                .SingleOrDefaultAsync();

            // Si no encontró ningún item con ese id, retorna false
            if (item == null) return false;

            // Marca el item como completado
            item.IsDone = true;

            // Guarda los cambios en la BD
            var saveResult = await _context.SaveChangesAsync();
            return saveResult == 1;
        }

        public async Task<bool> UpdateItemAsync(TodoItem item, ApplicationUser user)
        {
            var tarea = await _context.Items
                .Where(x => x.Id == item.Id && x.UserId == user.Id)
                .SingleOrDefaultAsync();

            if (tarea == null)
                return false;

            tarea.Title = item.Title;
            tarea.DueAt = item.DueAt;

            var saveResult = await _context.SaveChangesAsync();
            return saveResult > 0;
        }
    }
}