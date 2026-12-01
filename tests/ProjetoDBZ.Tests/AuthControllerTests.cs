using Microsoft.AspNetCore.Mvc;
using ProjetoDBZ.Controllers;
using ProjetoDBZ.DTO.User;
using ProjetoDBZ.Services.Interfaces;

namespace ProjetoDBZ.Tests;

public class AuthControllerTests
{
    [Fact]
    public async Task Register_ReturnsCreatedResult()
    {
        var controller = new AuthController(new MockUserService());
        var request = new RegisterRequestDto
        {
            Name = "Goku",
            Username = "goku",
            Email = "goku@capsulecorp.com",
            Password = "SenhaSegura123"
        };

        var result = await controller.Register(request);

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Login_ReturnsOkResult()
    {
        var controller = new AuthController(new MockUserService());
        var request = new LoginRequestDto
        {
            Username = "goku",
            Password = "SenhaSegura123"
        };

        var result = await controller.Login(request);

        Assert.IsType<OkObjectResult>(result);
    }

    private sealed class MockUserService : IUserService
    {
        public Task<IActionResult> Register(RegisterRequestDto request)
        {
            return Task.FromResult<IActionResult>(
                new CreatedResult(string.Empty, new { message = "Usuário registrado com sucesso." }));
        }

        public Task<IActionResult> Login(LoginRequestDto request)
        {
            return Task.FromResult<IActionResult>(
                new OkObjectResult(new { message = "Login bem-sucedido." }));
        }
    }
}
