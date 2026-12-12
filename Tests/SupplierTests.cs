using System.Collections.Generic;
using System.Linq;
using System;

using NUnit.Framework;
using FinalProjectEFFrameworkClasses.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests
{
    [TestFixture]
    public class SupplierTests
    {

        bitsContext? dbContext;
        Supplier? s;
        List<Supplier>? suppliers;

        [SetUp]
        public void Setup()
        {
            dbContext = new bitsContext();
           // dbContext.Database.ExecuteSqlRaw("call usp_testingResetData()");
        }

        [Test]
        public void GetAllTest()
        {
            suppliers = dbContext.Suppliers.OrderBy(s => s.SupplierId).ToList();
            Assert.AreEqual(8, suppliers.Count);
            Assert.AreEqual(1, suppliers[0].SupplierId);
            PrintAll(suppliers);
        }

        [Test]
        public void GetByPrimaryKeyTest()
        {
            s = dbContext.Suppliers.Find(1);
            Assert.IsNotNull(s);
            Assert.AreEqual(1, s.SupplierId);
            Console.WriteLine(s);
        }
        
        [Test]
        public void GetUsingWhere()
        {
            suppliers = dbContext.Suppliers.Where(s => s.Email == "sales@bsgcraft.com").OrderBy(i => i.SupplierId).ToList();
            Assert.AreEqual(1, suppliers.Count);
            Assert.AreEqual(1, suppliers[0].SupplierId);

            PrintAll(suppliers);
        }
        
        [Test]
        public void GetWithNameTest()
        {
            // get the customer whose id is 20 and all of the invoices for that customer
            s = dbContext.Suppliers.Where(s => s.SupplierId == 2).SingleOrDefault();
            Assert.IsNotNull(s);
            Assert.AreEqual("Malteurop Malting Company", s.Name);
            Assert.IsNotNull(s.SupplierId);
            Console.WriteLine(s);
        }
        
        [Test]
        public void GetWithJoinTest()
        {
            // get a list of objects that include the customer id, name, statecode and statename
            var suppliers = dbContext.Suppliers.Join(
               dbContext.UnitTypes,
               s => s.SupplierId,
               u => u.UnitTypeId,
               (s, w) => new { s.SupplierId, s.Name}).OrderBy(r => r.SupplierId).ToList();
            Assert.AreEqual(3, suppliers.Count);
            // I wouldn't normally print here but this lets you see what each object looks like
            foreach (var s in suppliers)
            {
                Console.WriteLine(s);
            }
        }
        
        [Test]
        public void DeleteTest()
        {
            s = dbContext.Suppliers.Find(22);
            dbContext.Suppliers.Remove(s);
            dbContext.SaveChanges();
            Assert.IsNull(dbContext.Suppliers.Find(22));
        }
        
        [Test]
        public void CreateTest()
        {
            s = new Supplier();
            s.Name = "Jo Brewers 4";
            s.Phone = "1112223344";
            s.Email = "jobrews@gmail.com";
            s.Website = "sdf";
            s.ContactFirstName = "jo";
            s.ContactLastName = "test";
            s.ContactPhone = "28374657884";
            s.ContactEmail = "emaail";
            s.Note = "note";

            dbContext.Suppliers.Add(s);
            dbContext.SaveChanges();
            Assert.IsNotNull(dbContext.Suppliers.Find(22));
        }
        
        [Test]
        public void UpdateTest()
        {
            s = dbContext.Suppliers.Find(2);
            s.SupplierId = 2;
            dbContext.Suppliers.Update(s);
            dbContext.SaveChanges();
            s = dbContext.Suppliers.Find(2);
            Assert.AreEqual(2, s.SupplierId);
        }
        
        public void PrintAll(List<Supplier> suppliers)
        {
            foreach (Supplier s in suppliers)
            {
                Console.WriteLine(s);
            }
        }

    }
}