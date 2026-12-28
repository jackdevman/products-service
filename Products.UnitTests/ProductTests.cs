using Products.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Products.UnitTests
{
    public class ProductTests
    {
        private static Product CreateProduct() => Product.Create("KCH-001", "Goku figure", "Brand New", 1500.50m, 1000m);

        [Fact]
        public void Create_WithValidValues_ReturnsActiveProduct()
        {
            var product = CreateProduct();

            Assert.Equal("KCH-001", product.ItemCode);
            Assert.Equal("Goku figure", product.Description);
            Assert.Equal("Brand New", product.Condition);
            Assert.Equal(1500.50m, product.Price);
            Assert.Equal(1000m, product.Cost);
            Assert.True(product.IsActive);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_WithEmptyItemCode_Throws(string itemCode)
        {
            Assert.Throws<ArgumentException>(() => Product.Create(itemCode, "Goku figure", "Brand New", 1500.50m, 1000m));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_WithEmptyDescription_Throws(string description)
        {
            Assert.Throws<ArgumentException>(() => Product.Create("KCH-001", description, "Brand New", 1500.50m, 1000m));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Create_WithEmptyCondition_Throws(string condition)
        {
            Assert.Throws<ArgumentException>(() => Product.Create("KCH-001", "Goku figure", condition, 1500.50m, 1000m));
        }

        [Fact]
        public void Update_WithNegativePrice_Throws()
        {
            var product = CreateProduct();

            Assert.Throws<ArgumentOutOfRangeException>(() => product.Update("Goku figure", "Brand New", -1m, 1000m));
        }

        [Fact]
        public void Update_WithNegativeCost_Throws()
        {
            var product = CreateProduct();

            Assert.Throws<ArgumentOutOfRangeException>(() => product.Update("Goku figure", "Brand New", 1500.50m, -1m));
        }

        [Fact]
        public void Deactivate_SetIsActiveToFalse()
        {
            var product = CreateProduct();

            product.Deactivate();

            Assert.False(product.IsActive);
        }
    }
}
