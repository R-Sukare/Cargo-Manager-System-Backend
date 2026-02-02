using Microsoft.VisualStudio.TestTools.UnitTesting;

using CargoManager.Controllers;

using CargoManager.Repositories;

using Microsoft.AspNetCore.Mvc;

using Moq;

using System.Threading.Tasks;

using System.Collections.Generic;

namespace CargoManager.Controllers.Tests

{

    [TestClass()]

    public class ProductControllerTests

    {

        private Mock<IProduct> _mockRepository;

        private ProductController _controller;

        [TestInitialize]

        public void Setup()

        {

            _mockRepository = new Mock<IProduct>();

            _controller = new ProductController(_mockRepository.Object);

        }

        [TestMethod()]

        public async Task GetProductByIdTest()

        {

            // Arrange

            var testProduct = new Product { ProductId = 1, ProductName = "Test Product" };

            _mockRepository.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(testProduct);

            // Act

            var result = await _controller.GetProductById(1) as OkObjectResult;

            // Assert

            Assert.IsNotNull(result);

            Assert.AreEqual(200, result.StatusCode);

            Assert.AreEqual(testProduct, result.Value);

        }

        [TestMethod()]

        public async Task GetProductById_NotFoundTest()

        {

            // Arrange

            _mockRepository.Setup(static repo => repo.GetByIdAsync(1)).ReturnsAsync((Product)null);

            // Act

            var result = await _controller.GetProductById(1);

            // Assert

            Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        }

        [TestMethod()]

        public async Task GetProductsByOrderIdTest()

        {

            // Arrange

            var products = new List<Product>

            {

                new Product { ProductId = 1, ProductName = "Product1" },

                new Product { ProductId = 2, ProductName = "Product2" }

            };

            _mockRepository.Setup(repo => repo.GetProductsByOrderIdAsync(1)).ReturnsAsync(products);

            // Act

            var result = await _controller.GetProductsByOrderId(1) as OkObjectResult;

            // Assert

            Assert.IsNotNull(result);

            Assert.AreEqual(200, result.StatusCode);

            Assert.AreEqual(products, result.Value);

        }

        [TestMethod()]

        public async Task AddProductTest()

        {

            // Arrange

            var product = new Product { ProductId = 1, ProductName = "New Product" };

            _mockRepository.Setup(repo => repo.AddAsync(product)).ReturnsAsync(true);

            // Act

            var result = await _controller.AddProduct(product) as CreatedAtActionResult;

            // Assert

            Assert.IsNotNull(result);

            Assert.AreEqual(201, result.StatusCode);

            Assert.AreEqual(product, result.Value);

        }

        [TestMethod()]

        public async Task UpdateProductTest()

        {

            // Arrange

            var product = new Product { ProductId = 1, ProductName = "Updated Product" };

            _mockRepository.Setup(repo => repo.UpdateAsync(product)).ReturnsAsync(true);

            // Act

            var result = await _controller.UpdateProduct(product);

            // Assert

            Assert.IsInstanceOfType(result, typeof(NoContentResult));

        }

        [TestMethod()]

        public async Task DeleteProductTest()

        {

            // Arrange

            _mockRepository.Setup(repo => repo.DeleteAsync(1)).ReturnsAsync(true);

            // Act

            var result = await _controller.DeleteProduct(1);

            // Assert

            Assert.IsInstanceOfType(result, typeof(NoContentResult));

        }

        [TestMethod()]

        public async Task DeleteProduct_NotFoundTest()

        {

            // Arrange

            _mockRepository.Setup(repo => repo.DeleteAsync(1)).ReturnsAsync(false);

            // Act

            var result = await _controller.DeleteProduct(1);

            // Assert

            Assert.IsInstanceOfType(result, typeof(NotFoundObjectResult));

        }

    }

}