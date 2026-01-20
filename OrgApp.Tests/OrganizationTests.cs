using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrgApp.Core;
using OrgApp.Data;
using OrgApp.Services;

namespace OrgApp.Tests
{
    [TestClass]
    public class OrganizationTests
    {
        [TestMethod]
        public void TC15_Phone_Empty_ShouldPass()
        {
            var r = OrganizationValidator.Validate("ABC Company", "", "a@b.com");
            Assert.IsTrue(r.IsValid);
        }

        [TestMethod]
        public void TC07_Email_Valid_ShouldPass()
        {
            var r = OrganizationValidator.Validate("ABC Company", null, "abc.def@domain.com");
            Assert.IsTrue(r.IsValid);
        }

        [TestMethod]
        public void TC13_OrgName_Length3_ShouldPass()
        {
            var r = OrganizationValidator.Validate("Abc", null, null);
            Assert.IsTrue(r.IsValid);
        }

        [TestMethod]
        public void TC14_OrgName_Length255_ShouldPass()
        {
            var name = new string('A', 255);
            var r = OrganizationValidator.Validate(name, null, null);
            Assert.IsTrue(r.IsValid);
        }

        [TestMethod]
        public void TC02_OrgName_Empty_ShouldFail()
        {
            var r = OrganizationValidator.Validate("", null, null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Organization Name is required", r.Errors["OrgName"]);
        }

        [TestMethod]
        public void TC03_OrgName_TooShort_ShouldFail()
        {
            var r = OrganizationValidator.Validate("ab", null, null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Organization Name length must be 3-255", r.Errors["OrgName"]);
        }

        [TestMethod]
        public void TC06_Email_Invalid_ShouldFail()
        {
            var r = OrganizationValidator.Validate("ABC Company", null, "a@");
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Email is invalid", r.Errors["Email"]);
        }

        [TestMethod]
        public void TC08_Phone_WithLetters_ShouldFail()
        {
            var r = OrganizationValidator.Validate("ABC Company", "09A123456", null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Phone must contain digits only", r.Errors["Phone"]);
        }

        [TestMethod]
        public void TC09_Phone_TooShort_ShouldFail()
        {
            var r = OrganizationValidator.Validate("ABC Company", "01234567", null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Phone length must be 9-12", r.Errors["Phone"]);
        }

        [TestMethod]
        public void TC10_Phone_TooLong_ShouldFail()
        {
            var r = OrganizationValidator.Validate("ABC Company", "0123456789012", null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Phone length must be 9-12", r.Errors["Phone"]);
        }

        // Service + SQLite in-memory
        private OrganizationService CreateService(out OrganizationRepository repo)
        {
            var connStr = "Data Source=:memory:";
            repo = new OrganizationRepository(connStr);
            repo.EnsureSchema();
            return new OrganizationService(repo);
        }

        [TestMethod]
        public void TC01_Save_Valid_ShouldSuccess_AndReturnId()
        {
            var svc = CreateService(out _);

            var (ok, id, errors, msg) = svc.Save("ABC Company", "Hanoi", "0123456789", "a@b.com");

            Assert.IsTrue(ok);
            Assert.IsNotNull(id);
            Assert.IsNull(errors);
            Assert.AreEqual("Save successfully", msg);
        }

        [TestMethod]
        public void TC05_Save_DuplicateName_NoCase_ShouldFail()
        {
            var svc = CreateService(out var repo);

            repo.Insert(new Organization { OrgName = "Vortex" });

            var (ok, id, errors, msg) = svc.Save("vOrTeX", null, null, null);

            Assert.IsFalse(ok);
            Assert.IsNull(id);
            Assert.IsNull(errors);
            Assert.AreEqual("Organization Name already exists", msg);
        }

        [TestMethod]
        public void TC11_Phone_Length9_ShouldPass()
        {
            var r = OrganizationValidator.Validate("ABC Company", "012345678", null);
            Assert.IsTrue(r.IsValid);
        }

        [TestMethod]
        public void TC12_Phone_Length12_ShouldPass()
        {
            var r = OrganizationValidator.Validate("ABC Company", "012345678901", null);
            Assert.IsTrue(r.IsValid);
        }

        // Bạn có thể thêm test boundary OrgName 255/256 nếu cần đủ 15
        [TestMethod]
        public void TC04_OrgName_TooLong256_ShouldFail()
        {
            var name = new string('A', 256);
            var r = OrganizationValidator.Validate(name, null, null);
            Assert.IsFalse(r.IsValid);
            Assert.AreEqual("Organization Name length must be 3-255", r.Errors["OrgName"]);
        }
    }
}
