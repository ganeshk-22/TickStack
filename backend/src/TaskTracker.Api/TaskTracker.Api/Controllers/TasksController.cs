using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;

namespace TaskTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _service;

        public TasksController(ITaskService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var tasks = await _service.GetAllAsync();
            return Ok(tasks);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id) {
            var task = await _service.GetByIdAsync(id);
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTaskRequest request) {
            var task = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id=task.Id},task);            
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateTaskRequest request)
        {
            var task = await _service.UpdateAsync(id, request);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id) {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            var completed = await _service.CompleteAsync(id);
            if (!completed) return NotFound();

            return NoContent();
        }
    }
}
