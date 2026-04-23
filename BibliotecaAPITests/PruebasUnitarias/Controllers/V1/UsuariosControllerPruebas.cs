using BibliotecaAPI.Controllers.V1;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Enitities;
using BibliotecaAPI.Services;
using BibliotecaAPITests.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using System.Security.Claims;

namespace BibliotecaAPITests.PruebasUnitarias.Controllers.V1
{
    [TestClass]
    public class UsuariosControllerPruebas : BasePruebas
    {
        private string nombreBD = Guid.NewGuid().ToString();
        private UserManager<Usuario> userManager = null!;
        private SignInManager<Usuario> signInManager = null!;
        private UsuariosController controller = null!;

        [TestInitialize]
        public void Setup()
        {
            var context = ConstruirContext(nombreBD);
            userManager = Substitute.For<UserManager<Usuario>>(
                Substitute.For<IUserStore<Usuario>>(), null, null, null, null, null, null, null, null);
            var miConfiguracion = new Dictionary<string, string>
            {
                {
                    "keyjwt", "ajsñdlfkjasñldfkjasñdlf322323ASDasdasdas"
                }
            };

            var configuration = new ConfigurationBuilder().AddInMemoryCollection(miConfiguracion!).Build();

            var contextAccessor = Substitute.For<IHttpContextAccessor>();

            var userClaimsFactory = Substitute.For<IUserClaimsPrincipalFactory<Usuario>>();

            signInManager = Substitute.For<SignInManager<Usuario>>(userManager, contextAccessor, userClaimsFactory, null, null, null, null);

            var servicioUsuarios = Substitute.For<IServiciosUsuarios>();

            var mapper = ConfigurarAutoMapper();

            controller = new UsuariosController(userManager, configuration, signInManager, servicioUsuarios, context, mapper);
        }

        [TestMethod]
        public async Task Registrar_DevuelveValidationProblem_CuandoNoEsExitoso()
        {
            //Preparación
            var mensajeError = "Prueba";
            var credenciales = new CredencialesUsuarioDTO { Email = "prueba@gmail.com", Password = "Prueba123!" };

            userManager.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>()).Returns(IdentityResult.Failed(new IdentityError
            {
                Code = "Prueba",
                Description = mensajeError
            }));

            //Prueba
            var respuesta = await controller.Registrar(credenciales);

            //Verificación
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: mensajeError, actual: problemDetails.Errors.Values.First().First());
        }

        [TestMethod]
        public async Task Registrar_DevuelveToken_CuandoEsExitoso()
        {
            //Preparación
            var credenciales = new CredencialesUsuarioDTO
            {
                Email = "prueba@gmail.com",
                Password = "aA123456!"
            };

            userManager.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>()).Returns(IdentityResult.Success);

            var usuarioMock = new Usuario
            {
                Email = credenciales.Email,
                UserName = credenciales.Email
            };

            userManager.FindByEmailAsync(Arg.Any<string>())
                .Returns(usuarioMock);

            userManager.GetClaimsAsync(Arg.Any<Usuario>())
                .Returns(new List<Claim>());



            //Prueba
            var respuesta = await controller.Registrar(credenciales);

            //Verificación
            Assert.IsNotNull(respuesta.Value);
            Assert.IsNotNull(respuesta.Value.Token);
        }

        [TestMethod]
        public async Task Login_DevuelvaValidationProblem_CuandoUsuarioNoExiste()
        {
            //Preparación
            var mensajeError = "Login Incorrecto";
            var credenciales = new CredencialesUsuarioDTO
            {
                Email = "prueba@gmail.com",
                Password = "aA123456!"
            };

            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(null!));

            //Prueba

            var respuesta = await controller.Login(credenciales);


            //Verificación
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: mensajeError, actual: problemDetails.Errors.Values.First().First());
        }

        [TestMethod]
        public async Task Login_DevuelvaValidationProblem_CuandoLoginEsIncorrecto()
        {
            //Preparación
            var mensajeError = "Login Incorrecto";
            var credenciales = new CredencialesUsuarioDTO
            {
                Email = "prueba@gmail.com",
                Password = "aA123456!"
            };

            var usuario = new Usuario
            {
                Email = credenciales.Email
            };

            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(usuario));

            signInManager.CheckPasswordSignInAsync(usuario, credenciales.Password, false)
                .Returns(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            //Prueba

            var respuesta = await controller.Login(credenciales);


            //Verificación
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: mensajeError, actual: problemDetails.Errors.Values.First().First());
        }

        [TestMethod]
        public async Task Login_DevuelveToken_CuandoLoginEsCorrecto()
        {
            //Preparación
            var credenciales = new CredencialesUsuarioDTO
            {
                Email = "prueba@gmail.com",
                Password = "aA123456!"
            };

            var usuario = new Usuario
            {
                Email = credenciales.Email
            };

            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(usuario));

            signInManager.CheckPasswordSignInAsync(usuario, credenciales.Password, false)
                .Returns(Microsoft.AspNetCore.Identity.SignInResult.Success);

            //Prueba

            var respuesta = await controller.Login(credenciales);


            //Verificación
            Assert.IsNotNull(respuesta.Value);
            Assert.IsNotNull(respuesta.Value.Token);
        }
    }
}
