using BibliotecaAPI.Validations;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaAPITests.PruebasUnitarias.Validaciones
{
    [TestClass]
    public class PrimeraLetraMayusculaAttributeTest
    {
        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        [DataRow("Carlos")]
        public void IsValid_RetornoExitoso_SiValueNoTieneLaPrimeraLetraMinuscula(string value)
        {
            //Preparación
            var primeraLetraMayusculaAttribute = new FirstMayusAttribute();
            var validationContext = new ValidationContext(new object());


            //Prueba
            var resultado = primeraLetraMayusculaAttribute.GetValidationResult(value, validationContext);


            //Verificación
            Assert.AreEqual(expected: ValidationResult.Success, actual: resultado);
        }

        [TestMethod]
        [DataRow("carlos")]
        public void IsValid_RetornoError_SiValueNoTieneLaPrimeraLetraMinuscula(string value)
        {
            //Preparación
            var primeraLetraMayusculaAttribute = new FirstMayusAttribute();
            var validationContext = new ValidationContext(new object());


            //Prueba
            var resultado = primeraLetraMayusculaAttribute.GetValidationResult(value, validationContext);


            //Verificación
            Assert.AreEqual(expected: "La primera letra debe ser mayuscula", actual: resultado!.ErrorMessage);
        }
    }
}
