
using StockManager.Core.InventoryService;
using StockManager.Core.Models;
using System.ComponentModel.Design;
using System.Reflection;
using System.Xml.Linq;

namespace StockManager.Tests
{
    [TestClass]
    public sealed class TestSolution
    {
        private InventoryService _service;

        [TestInitialize]
        public void SetUp()
        {
            _service = new InventoryService();
        }
        

        //Test1) 3 inputs for AddStock - maybe a DataTestmethod for the null values
        // all correct values - check correct value
        // check correct large values

        [TestMethod]
        [DataRow("Laptop", 799.99, 10)]
        [DataRow("Mouse", 19.99, 25)]
        [DataRow("Keyboard", 49.99, 15)]
        [DataRow("PC", 409.99, 0)]
        public void AddStock_ValidItems_AddsSuccessfully(string name, double price, int quantity)
        {
            _service.AddStock(name, (decimal)price, quantity);

            StockItem? result = _service.SearchStock(name);

            Assert.IsNotNull(result);
            Assert.AreEqual(name, result.Name);
            Assert.AreEqual((decimal)price, result.Price);
            Assert.AreEqual(quantity, result.Quantity);
        }

        [TestMethod]
        public void AddStock_MultipleItems_GeneratesIncrementingIds()
        {
            _service.AddStock("Laptop", 799.99m, 10);
            _service.AddStock("Mouse", 19.99m, 25);
            _service.AddStock("Keyboard", 49.99m, 15);
            _service.AddStock("PC", 409.99m, 0);

            StockItem? laptop = _service.SearchStock("Laptop");
            StockItem? mouse = _service.SearchStock("Mouse");
            StockItem? keyboard = _service.SearchStock("Keyboard");
            StockItem? pc = _service.SearchStock("PC");

            Assert.AreEqual(1, laptop!.Id);
            Assert.AreEqual(2, mouse!.Id);
            Assert.AreEqual(3, keyboard!.Id);
            Assert.AreEqual(4, pc!.Id);
        }

        // Null or empty for name
        [TestMethod]
        [DataRow("", 10.99, 10)]
        [DataRow(null, 11.99, 11)]
        [DataRow(" ", 12.99, 12)]
        public void TestAddStockNullOrEmptyName(string name, double price, int quantity)
        {
            Assert.Throws<ArgumentNullException>(() => _service.AddStock(name, (decimal)price, quantity));
        }

        // negative values for quantity - error
        // negative values for price - error
        [TestMethod]
        [DataRow("Pear", -10.99, 10)]
        [DataRow("Grape", 10.99, -10)]
        public void TestAddStockNegativeValues(string name, double price, int quantity)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.AddStock(name, (decimal)price, quantity));
        }

        [TestMethod]
        public void TestAddStockZeroPrice()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.AddStock("Radio", 0.00m, 12));
        }

        [TestMethod]
        public void TestAddStockDuplicateName()
        {
            _service.AddStock("Charger", 8.99m, 22);
            Assert.Throws<ArgumentException>(() => _service.AddStock("Charger", 12.99m, 34));
        }


        //Test2) view stock - testMethod
        // one test empty list
        // one test list with size greater than 1

        [TestMethod]
        public void TestViewEmptyList()
        {
            IReadOnlyList<StockItem>? testFullStock = _service.ViewStock();
            Assert.IsEmpty(testFullStock);
        }


        [TestMethod]
        public void TestViewNotEmptyList()
        {
            StockItem chargeObj = new StockItem { Id = 1, Name = "Charger", Price = 8.99m, Quantity = 22 };
            StockItem cableObj = new StockItem { Id = 2, Name = "Cable", Price = 23.99m, Quantity = 10 };
            IReadOnlyList<StockItem> testExpected = [chargeObj, cableObj];
            _service.AddStock("Charger", 8.99m, 22);
            _service.AddStock("Cable", 23.99m, 10);
            IReadOnlyList<StockItem> testFullStock = _service.ViewStock();
            Assert.AreEqual(testExpected.Count, testFullStock.Count);

            for (int i = 0; i < testExpected.Count; i++)
            {
                Assert.AreEqual(testExpected[i].Id, testFullStock[i].Id);
                Assert.AreEqual(testExpected[i].Name, testFullStock[i].Name);
                Assert.AreEqual(testExpected[i].Price, testFullStock[i].Price);
                Assert.AreEqual(testExpected[i].Quantity, testFullStock[i].Quantity);
            }
        }

        // Test 3) search stock
        // incorrect name
        // null name
        // empty name
        // correct name in list of multiple names

        [TestMethod]
        public void TestSearchEmptyList()
        {
            Assert.Throws<KeyNotFoundException>(() => _service.SearchStock("name"));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        [DataRow(" ")]
        public void TestSearchEmptyNullNameString(string name)
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<ArgumentNullException>(() => _service.SearchStock(name));
        }

        [TestMethod]
        public void TestSearchIncorrectName()
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<KeyNotFoundException>(() => _service.SearchStock("name"));
        }

        [TestMethod]
        public void TestSearchIncorrectCapitalisation()
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<KeyNotFoundException>(() => _service.SearchStock("cable"));
        }

        [TestMethod]
        public void TestSearchCorrectNameInLargeList()
        {
            StockItem cableObj = new StockItem { Id = 1, Name = "Cable", Price = 23.99m, Quantity = 10 };
            _service.AddStock("Cable", 23.99m, 10);
            _service.AddStock("Laptop", 799.99m, 10);
            _service.AddStock("Mouse", 19.99m, 25);
            _service.AddStock("Keyboard", 49.99m, 15);
            _service.AddStock("PC", 409.99m, 0);
            StockItem? testStockItem = _service.SearchStock("Cable");
            Assert.IsNotNull(testStockItem);
            Assert.AreEqual(cableObj.Name, testStockItem.Name);
            Assert.AreEqual(cableObj.Price, testStockItem.Price);
            Assert.AreEqual(cableObj.Quantity, testStockItem.Quantity);
        }

        // Test 4) update
        // name empty 
        // name null
        // quantity less than 0
        // quantity greater than 0
        //incorrect name
        // correct name

        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        [DataRow(" ")]
        public void TestUpdateItemNameEmptyOrNull(string name)
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<ArgumentNullException>(() => _service.UpdateStock(name, 4));
        }

        [TestMethod]
        public void TestUpdateItemQuantityLessThanZero()
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<ArgumentOutOfRangeException>(() => _service.UpdateStock("Cable", -10));
        }

        [TestMethod]
        public void TestUpdateItemIncorrectName()
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<KeyNotFoundException>(() => _service.UpdateStock("cable", 12));
        }


        [TestMethod]
        [DataRow("Laptop", 20, 20)]
        [DataRow("Cable", 0, 0)]
        [DataRow("Mouse", 14, 14)]
        public void TestUpdateItemCorrectName(string name, int quantity, int expected)
        {

            //StockItem chargeObj = new StockItem { Id = 1, Name = "Charger", Price = 23.99m, Quantity = 10 };
            //StockItem laptopObj = new StockItem { Id = 2, Name = "Laptop", Price = 799.99m, Quantity = 20 };
            //StockItem mouseObj = new StockItem { Id = 3, Name = "Mouse", Price = 19.99m, Quantity = 39 };
          
            _service.AddStock("Cable", 23.99m, 10);
            _service.AddStock("Laptop", 799.99m, 10);
            _service.AddStock("Mouse", 19.99m, 25);
            _service.UpdateStock(name, quantity);

            StockItem? testObj = _service.SearchStock(name);
            Assert.IsNotNull(testObj);
            Assert.AreEqual(name, testObj.Name);
            Assert.AreEqual(expected, testObj.Quantity);

        }

        [TestMethod]
        public void TestMultipleUpdatesOnSameItem()
        {
            StockItem cableObj = new StockItem { Id = 1, Name = "Cable", Price = 23.99m, Quantity = 30 };
            _service.AddStock("Cable", 23.99m, 10);
            _service.UpdateStock("Cable", 12);
            _service.UpdateStock("Cable", 30);

            StockItem? testStockItem = _service.SearchStock("Cable");
            Assert.IsNotNull(testStockItem);
            Assert.AreEqual(cableObj.Name, testStockItem.Name);
            Assert.AreEqual(cableObj.Price, testStockItem.Price);
            Assert.AreEqual(cableObj.Quantity, testStockItem.Quantity);
        }

        //Test 5)delete stock
        // name empty
        // name null
        // incorrect name
        // correct name - item removed

        [TestMethod]
        [DataRow("")]
        [DataRow(null)]
        [DataRow(" ")]
        public void TestDeleteItemNameEmptyOrNull(string name)
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<ArgumentNullException>(() => _service.DeleteStock(name));
        }

        [TestMethod]
        public void TestDeleteItemIncorrectName()
        {
            _service.AddStock("Cable", 23.99m, 10);
            Assert.Throws<KeyNotFoundException>(() => _service.DeleteStock("cable"));
        }

        [TestMethod]
        public void TestDeleteItemCorrectName()
        {
            _service.AddStock("Cable", 23.99m, 10);
            _service.AddStock("Laptop", 799.99m, 10);
            _service.AddStock("Mouse", 19.99m, 25);
            _service.DeleteStock("Mouse");
            //Meaning the Mouse stock item was deleted
            Assert.Throws<KeyNotFoundException>(() => _service.SearchStock("Mouse"));
            Assert.IsNotNull(_service.SearchStock("Cable"));
            Assert.IsNotNull(_service.SearchStock("Laptop"));

            Assert.AreEqual(2, _service.ViewStock().Count);
        }
    }
}
