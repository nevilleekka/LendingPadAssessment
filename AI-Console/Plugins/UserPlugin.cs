using BusinessEntities;
using BusinessEntities.Base;
using Core.Services.Users;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using WebApi.Controllers;
using WebApi.Models.Users;

namespace AI_Console.Plugins;



public class UserPlugin
{
    private readonly ICreateUserService _createUserService;
    private readonly IDeleteUserService _deleteUserService;
    private readonly IGetUserService _getUserService;
    private readonly IUpdateUserService _updateUserService;

    public UsersController _usersController;

    public UserPlugin(ICreateUserService createUserService, IDeleteUserService deleteUserService, IGetUserService getUserService, IUpdateUserService updateUserService)
    {
        _createUserService = createUserService;
        _deleteUserService = deleteUserService;
        _getUserService = getUserService;
        _updateUserService = updateUserService;

    }

    [KernelFunction("create_new_user")]
    [Description("Creates a new user")]
    public User CreateUser(Guid id, string name, string email, UserTypes type, decimal annualSalary, string[] tags)
    {
        if (email == null) { throw new Exception("Email Cannot be null "); }
        if (name == null) { throw new Exception("Name Cannot be null "); }

 
        var user = _createUserService.Create(id, name, email, type, annualSalary, tags);
        return user;
    }

    [KernelFunction("update_user")]
    [Description("Gets the state of a particular light")]
    public User UpdateUserAsync(Guid id, string name, string email, UserTypes type, decimal annualSalary, string[] tags)
    {

        User user = _getUserService.GetUser(id);
        if (user == null)
        {
            throw new Exception($"User with id {id}, Not Found!");
        }
        _updateUserService.Update(ref user, name, email, type, annualSalary, tags);
        return user;
    }

    [KernelFunction("delete_user")]
    [Description("Changes the state of the light")]
    public async Task<User?> DeleteUserAsync(Guid userId)
    {
        User user = _getUserService.GetUser(userId);
        if (user == null)
        {
            throw new Exception("User Not Found");
        }
        _deleteUserService.Delete(user);
        return user;
    }

    [KernelFunction("get_all_users")]
    [Description("Gets list of all users")]
    public IEnumerable<User> GetAllUsers()
    {

        IEnumerable<User> users;
        try
        {
            users = _getUserService.GetAllUsers();
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
        return users;
    }

    [KernelFunction("get_user")]
    [Description("Gets a user")]
    public User GetUser([Description("The ID of User")] Guid id)
    {
        User user = _getUserService.GetUser(id);
        return user;
    }

    [KernelFunction("get_users")]
    [Description("Gets list of users")]
    public IEnumerable<User> GetUsers([Description("Type of User")] UserTypes? type = null, string name = null, string email = null)
    {
        var users = _getUserService.GetUsers(name: name, email: email, userType: type)

                                   .ToList();
        return users;
    }

    [KernelFunction("delete_users")]
    [Description("Deletes All Users and returns number of deleted users")]
    public int DeleteAllUsers()
    {
        int userCount = _getUserService.GetCount();
        _deleteUserService.DeleteAll();
        return userCount;
    }

    [KernelFunction("get_users_by_tag")]
    [Description("Get list of Users by Tag")]
    public IEnumerable<User> GetUsersByTag([Description("List of Tags that might belong to a user")] string[] tags)
    {
        var users = _getUserService.GetUsers(tags);
        return users;
    }
}

