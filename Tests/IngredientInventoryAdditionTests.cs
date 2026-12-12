using System.Collections.Generic;
using System.Linq;
using System;

using NUnit.Framework;
using FinalProjectEFFrameworkClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests
{
    [TestFixture]
    public class IngredientInventoryAdditionTests
    {

        bitsContext? dbContext;
        IngredientInventoryAddition? iia;
        List<IngredientInventoryAddition>? ingredientInventoryAdditions;

        [SetUp]
        public void Setup()
        {
            dbContext = new bitsContext();
           // dbContext.Database.ExecuteSqlRaw("call usp_testingResetData()");
        }

        [Test]
        public void GetAllTest()
        {
            ingredientInventoryAdditions = dbContext.IngredientInventoryAdditions.OrderBy(iia => iia.IngredientInventoryAdditionId).ToList();
            Assert.AreEqual(35, ingredientInventoryAdditions.Count);
            Assert.AreEqual(2, ingredientInventoryAdditions[0].IngredientInventoryAdditionId);
            PrintAll(ingredientInventoryAdditions);
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            iia = dbContext.IngredientInventoryAdditions.Find(2);
            Assert.IsNotNull(iia);
            Assert.AreEqual(2, iia.IngredientInventoryAdditionId);
            Console.WriteLine(iia);
        }

        [Test]
        public void GetUsingWhere()
        {
            ingredientInventoryAdditions = dbContext.IngredientInventoryAdditions.Where(iia => iia.Supplier.SupplierId == 1).OrderBy(iia => iia.IngredientInventoryAdditionId).ToList();
            Assert.AreEqual(11, ingredientInventoryAdditions.Count);
            Assert.AreEqual(854, ingredientInventoryAdditions[0].IngredientId);

            PrintAll(ingredientInventoryAdditions);
        }

        [Test]
        public void GetWithSuppliersTest()
        {
            // get the customer whose id is 20 and all of the invoices for that customer
            iia = dbContext.IngredientInventoryAdditions.Include("Supplier").Where(iia => iia.IngredientInventoryAdditionId == 4).SingleOrDefault();
            Assert.IsNotNull(iia);
            Assert.AreEqual(1084, iia.IngredientId);
            Assert.IsNotNull(iia.Supplier);
            Console.WriteLine(iia);
        }

        [Test]
        public void GetWithJoinTest()
        {
            // get a list of objects that include the customer id, name, statecode and statename
            var ingredientInventoryAdditions = dbContext.IngredientInventoryAdditions.Join(
               dbContext.Suppliers,
               iia => iia.SupplierId,
               s => s.SupplierId,
               (iia, s) => new { iia.IngredientInventoryAdditionId, iia.IngredientId, iia.SupplierId, s.Name }).OrderBy(r => r.IngredientInventoryAdditionId).ToList();
            Assert.AreEqual(35, ingredientInventoryAdditions.Count);
            // I wouldn't normally print here but this lets you see what each object looks like
            foreach (var iia in ingredientInventoryAdditions)
            {
                Console.WriteLine(iia);
            }
        }

        [Test]
        public void DeleteTest()
        {
            iia = dbContext.IngredientInventoryAdditions.Find(701);
            dbContext.IngredientInventoryAdditions.Remove(iia);
            dbContext.SaveChanges();
            Assert.IsNull(dbContext.IngredientInventoryAdditions.Find(701));
        }

        [Test]
        public void CreateTest()
        {
            iia = new IngredientInventoryAddition();
            iia.IngredientInventoryAdditionId = 701;
            iia.IngredientId = 1;
            iia.OrderDate = DateTime.Now;
            iia.EstimatedDeliveryDate = DateTime.Now.AddDays(7);
            iia.TransactionDate = DateTime.Now;
            iia.SupplierId = 1;
            iia.Quantity = 0;
            iia.QuantityRemaining = 0;
            iia.UnitCost = 0;
            iia.Ingredient = null;
            iia.Supplier = null;
            dbContext.IngredientInventoryAdditions.Add(iia);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.IngredientInventoryAdditions.Find(701));
        }

        [Test]
        public void UpdateTest()
        {
            iia = dbContext.IngredientInventoryAdditions.Find(2);
            iia.IngredientInventoryAdditionId = 2;
            dbContext.IngredientInventoryAdditions.Update(iia);
            dbContext.SaveChanges();
            iia = dbContext.IngredientInventoryAdditions.Find(2);
            Assert.AreEqual(2, iia.IngredientId);
        }

        public void PrintAll(List<IngredientInventoryAddition> ingredientInventoryAdditions)
        {
            foreach (IngredientInventoryAddition iia in ingredientInventoryAdditions)
            {
                Console.WriteLine(iia);
            }
        }

    }
}