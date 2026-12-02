using Microsoft.AspNetCore.Mvc;
using Moq;
using ProjetoDBZ.Controllers;
using ProjetoDBZ.DTO.User;
using ProjetoDBZ.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ProjetoDBZ.Tests;

public class AuthControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _controller = new AuthController(_userServiceMock.Object);
    }

    [Fact]
    public async Task Register_ReturnsCreatedResult()
    {
        var request = new RegisterRequestDto
        {
            Name = "Goku",
            Username = "goku",
            Email = "goku@capsulecorp.com",
            Password = "SenhaSegura123"
        };

        _userServiceMock.Setup(service => service.Register(request))
            .ReturnsAsync(new CreatedResult(string.Empty, new { message = "Usuário registrado com sucesso." }));

        var result = await _controller.Register(request);

        var createdResult = Assert.IsType<CreatedResult>(result);

        var createdResponse = Assert.IsType<CreatedResult>(result);
        Assert.Equal(201, createdResponse.StatusCode);

        _userServiceMock.Verify(service => service.Register(request), Times.Once);
    }

    [Fact]
    public async Task Login_ReturnsOkResult()
    {
        var request = new LoginRequestDto
        {
            Username = "goku",
            Password = "SenhaSegura123"
        };

        _userServiceMock.Setup(service => service.Login(request))
            .ReturnsAsync(new OkObjectResult(new { message = "Login bem-sucedido." }));

        var result = await _controller.Login(request);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);

        _userServiceMock.Verify(service => service.Login(request), Times.Once);
    }



    [Fact]
    public void LoginRequestDto_ShouldFail_WhenPasswordIsMissing()
    {
        // Arrange
        var request = new LoginRequestDto
        {
            Username = "goku"
        };

        var validationResults = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            validationResults,
            validateAllProperties: true
        );

        // Assert
        Assert.False(isValid);

        Assert.Contains(
            validationResults,
            x => x.ErrorMessage == "A senha é obrigatória."
        );
    }

    [Fact]
    public async Task Login_ReturnsBadRequest_WhenModelStateIsInvalid()
    {
        // Arrange
        var controller = new AuthController(_userServiceMock.Object);

        controller.ModelState.AddModelError(
            "Password",
            "A senha é obrigatória."
        );

        var request = new LoginRequestDto
        {
            Username = "goku"
        };

        // Act
        var result = await controller.Login(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result);

        _userServiceMock.Verify(
            x => x.Login(It.IsAny<LoginRequestDto>()),
            Times.Never
        );
    }

}
