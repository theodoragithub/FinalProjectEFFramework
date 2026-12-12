using System.Collections.Generic;
using System.Linq;
using System;

using NUnit.Framework;
using FinalProjectEFFrameworkClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests
{
    [TestFixture]
    public class IngredientTests
    {

        bitsContext? dbContext;
        Ingredient? i;
        List<Ingredient>? ingredients;

        [SetUp]
        public void Setup()
        {
            dbContext = new bitsContext();
           // dbContext.Database.ExecuteSqlRaw("call usp_testingResetData()");
        }

        [Test]
        public void GetAllTest()
        {
            ingredients = dbContext.Ingredients.OrderBy(i => i.IngredientId).ToList();
            Assert.AreEqual(1151, ingredients.Count);
            Assert.AreEqual(1, ingredients[0].IngredientId);
            PrintAll(ingredients);
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            i = dbContext.Ingredients.Find(1);
            Assert.IsNotNull(i);
            Assert.AreEqual(1, i.IngredientId);
            Console.WriteLine(i);
        }

        [Test]
        public void GetUsingWhere()
        {
            ingredients = dbContext.Ingredients.Where(i => i.UnitType.UnitTypeId == 1).OrderBy(i => i.IngredientId).ToList();
            Assert.AreEqual(14, ingredients.Count);
            Assert.AreEqual(754, ingredients[0].IngredientId);

            PrintAll(ingredients);
        }

        [Test]
        public void GetWithUnitTypeTest()
        {
            // get the customer whose id is 20 and all of the suppliers for that addition record
            i = dbContext.Ingredients.Include("UnitType").Where(i => i.IngredientId == 2).SingleOrDefault();
            Assert.IsNotNull(i);
            Assert.AreEqual(2, i.IngredientId);
            Assert.IsNotNull(i.UnitType);
            Console.WriteLine(i);
        }
        
        [Test]
        public void GetWithJoinTest()
        {
            // get a list of objects that include the customer id, name, statecode and statename
            var ingredients = dbContext.Ingredients.Join(
               dbContext.UnitTypes,
               i => i.UnitTypeId,
               u => u.UnitTypeId,
               (i, s) => new { i.IngredientId, i.UnitTypeId}).OrderBy(r => r.IngredientId).ToList();
            Assert.AreEqual(1151, ingredients.Count);
            // I wouldn't normally print here but this lets you see what each object looks like
            foreach (var iis in ingredients)
            {
                Console.WriteLine(iis);
            }
        }
        
        [Test]
        public void DeleteTest()
        {
            i = dbContext.Ingredients.Find(1151);
            dbContext.Ingredients.Remove(i);
            dbContext.SaveChanges();
            Assert.IsNull(dbContext.Ingredients.Find(1151));
        }

        [Test]
        public void CreateTest()
        {
            i = new Ingredient();
            i.Name = "Rye1";
            i.Version = 1;
            i.IngredientTypeId = 1;
            i.OnHandQuantity = 10;
            i.UnitTypeId = 1;
            i.UnitCost = 1;
            i.ReorderPoint = 0;
            i.Notes = "NA";

            dbContext.Ingredients.Add(i);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.Ingredients.Find(1149));
        }
        
        [Test]
        public void UpdateTest()
        {
            i = dbContext.Ingredients.Find(2);
            i.IngredientId = 2;
            dbContext.Ingredients.Update(i);
            dbContext.SaveChanges();
            i = dbContext.Ingredients.Find(2);
            Assert.AreEqual(2, i.IngredientId);
        }
        
        public void PrintAll(List<Ingredient> ingredients)
        {
            foreach (Ingredient i in ingredients)
            {
                Console.WriteLine(i);
            }
        }

    }
}