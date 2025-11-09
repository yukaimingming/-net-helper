using JinYiHelp.IpHelp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JYKJTest
{
    [TestClass]
   public class IpTest
    {
       

        [TestMethod]
        public void IsValidIPTest()
        {
            bool is_bool = IpHelper.IsValidIP("113.103.113.173");
            Assert.AreEqual(is_bool, true);
        }

        [TestMethod]
        public void IsValidProxyTeST()
        {
            bool is_bool = IpHelper.IsValidProxy("113.103.113.173:888");
            Assert.AreEqual(is_bool, true);
        }


    }
}
