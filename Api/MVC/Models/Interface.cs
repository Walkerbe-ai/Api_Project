using Refit;
using Api.Models;

namespace MVC.Models
{
    public interface InterfaceClient
    {
        [Get("/users")]
        Task<IEnumerable<Users>> GetAllUsers();
        [Get("/tasks")]
        Task<IEnumerable<Tasks>> GetAllTasks();

        [Get("/users/{id}")]
        Task<Users> GetUser(int id);
        [Get("/tasks/{id}")]
        Task<Tasks> GetTask(int id);

        [Post("/users")]
        Task<Users> CreateUser([Body] Users user);
        [Post("/tasks")]
        Task CreateTask([Body] TaskDTO task);

        [Put("/users/{id}")]
        Task EditUser(int id, [Body] Users user);
        [Put("/tasks/{id}")]
        Task EditTask(int id, [Body] Tasks task);

        [Delete("/users/{id}")]
        Task DeleteUser(int id);
        [Delete("/tasks/{id}")]
        Task DeleteTask(int id);

        [Post("/users/SignIn")]
        Task<string> Authorize([Body] UserDTO user);

    }
}
