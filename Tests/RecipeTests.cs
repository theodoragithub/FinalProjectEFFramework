using System.Collections.Generic;
using System.Linq;
using System;

using NUnit.Framework;
using FinalProjectEFFrameworkClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests
{
    [TestFixture]
    public class RecipeTests
    {

        bitsContext? dbContext;
        Recipe? r;
        List<Recipe>? recipes;

        [SetUp]
        public void Setup()
        {
            dbContext = new bitsContext();
           // dbContext.Database.ExecuteSqlRaw("call usp_testingResetData()");
        }

        [Test]
        public void GetAllTest()
        {
            recipes = dbContext.Recipes.OrderBy(r => r.RecipeId).ToList();
            Assert.AreEqual(6, recipes.Count);
            Assert.AreEqual(1, recipes[0].RecipeId);
            PrintAll(recipes);
        }
        
        [Test]
        public void GetByPrimaryKeyTest()
        {
            r = dbContext.Recipes.Find(1);
            Assert.IsNotNull(r);
            Assert.AreEqual(1, r.RecipeId);
            Console.WriteLine(r);
        }
        
        [Test]
        public void GetUsingWhere()
        {
            recipes = dbContext.Recipes.Where(r => r.Version== 1).OrderBy(r => r.RecipeId).ToList();
            Assert.AreEqual(4, recipes.Count);
            Assert.AreEqual(1, recipes[0].RecipeId);

            PrintAll(recipes);
        }
        
        [Test]
        public void GetWithNameTest()
        {
            
            r = dbContext.Recipes.Where(r => r.RecipeId == 2).SingleOrDefault();
            Assert.IsNotNull(r);
            Assert.AreEqual("Krampus' Special Sauce", r.Name);
            Assert.IsNotNull(r.RecipeId);
            Console.WriteLine(r);
        }
       
       
       [Test]
       public void DeleteTest()
       {
           r = dbContext.Recipes.Find(8);
           dbContext.Recipes.Remove(r);
           dbContext.SaveChanges();
           Assert.IsNull(dbContext.Recipes.Find(8));
       }

       [Test]
       public void CreateTest()
       {
           r = new Recipe();
           r.Name = "SuperBrew";
           r.Date = DateTime.Now;
           r.StyleId = 1;
           r.Volume = 10;
           r.Brewer = "Brewer10";
           r.BoilTime = 1;
           r.BoilVolume = 0;
           r.Efficiency = 1;
           r.Version = 10;
           r.FermentationStages = 1;
           r.EstimatedOg = 1;
           r.EstimatedFg = 0;
           r.EstimatedColor = 2;
           r.EstimatedAbv = 1;
           r.ActualEfficiency = 0;
           r.EquipmentId = 1;
           r.CarbonationUsed = "Yes";
           r.ForcedCarbonation = 1;
           r.KegPrimingFactor = 1;
           r.CarbonationTemp = 0;
           r.MashId = 1;

           dbContext.Recipes.Add(r);
           dbContext.SaveChanges();
           Assert.IsNotNull(dbContext.Recipes.Find(1));
       }

       [Test]
       public void UpdateTest()
       {
           r = dbContext.Recipes.Find(1);
           r.RecipeId = 1;
           dbContext.Recipes.Update(r);
           dbContext.SaveChanges();
           r = dbContext.Recipes.Find(r.RecipeId);
           Assert.AreEqual(1, r.RecipeId);
       }
       
        public void PrintAll(List<Recipe> recipes)
        {
            foreach (Recipe r in recipes)
            {
                Console.WriteLine(r);
            }
        }

    }
}