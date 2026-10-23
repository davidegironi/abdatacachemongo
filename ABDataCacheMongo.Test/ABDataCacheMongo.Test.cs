using NUnit.Framework;
using System;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.DataCache.Mongo.Test
{
    [TestFixture]
    public partial class ABDataCacheMongoTest
    {
        ABDataCacheMongo dataCacheMongo = null;

        public ABDataCacheMongoTest()
        {
            string configFile = Path.Combine(TestContext.CurrentContext.TestDirectory, typeof(ABDataCacheMongoTest).Assembly.GetName().Name + ".dll.config");
            var configMap = new ExeConfigurationFileMap { ExeConfigFilename = configFile };
            Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configMap, ConfigurationUserLevel.None);
            string connectionString = config.AppSettings.Settings["datacachemongoConnectionString"]?.Value;

            dataCacheMongo = new ABDataCacheMongo(connectionString);

            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
        }

        [Test]
        public void Count()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(-1));
            Assert.That(dataCacheMongo.Upsert("test", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(0));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Truncate()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test2", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(0));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Upsert()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.That(dataCacheMongo.Upsert("test2", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Get()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test", "test"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Get("test"), Is.EqualTo("test"));
            Assert.That(dataCacheMongo.Get("test", ".est2"), Is.EqualTo(null));
            Assert.That(dataCacheMongo.Get("test", ".es*"), Is.EqualTo("test"));
            Assert.That(dataCacheMongo.Upsert("test", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Get("test"), Is.EqualTo("test2"));
            Assert.That(dataCacheMongo.Get("test", ".es*"), Is.EqualTo("test2"));
            Assert.That(dataCacheMongo.Get("test", ".est2"), Is.EqualTo("test2"));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void GetLike()
        {
            bool isfound = false;
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test_101", "test1"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_202", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_312", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Get("test", ref isfound), Is.EqualTo(null));
            Assert.That(isfound, Is.EqualTo(false));
            Assert.That(dataCacheMongo.Get("test_101", ref isfound), Is.EqualTo("test1"));
            Assert.That(isfound, Is.EqualTo(true));
            Assert.That(dataCacheMongo.GetLike("test_*").Length, Is.EqualTo(3));
            Assert.That(dataCacheMongo.GetLike("test_.0.").Length, Is.EqualTo(2));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void GetLikeOrder()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test_101", "test1", DateTime.Now.AddDays(-1)), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_202", "test2", DateTime.Now), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_312", "test3", DateTime.Now.AddDays(1)), Is.EqualTo(true));
            Assert.That(dataCacheMongo.GetLike("test_*", true)[0].Value, Is.EqualTo("test1"));
            Assert.That(dataCacheMongo.GetLike("test_*", false)[0].Value, Is.EqualTo("test3"));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Remove()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test1", "test1"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test2", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.That(dataCacheMongo.Remove("test3"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.That(dataCacheMongo.Upsert("test3", "test3"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("tesa4", "tesa4"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            Assert.That(dataCacheMongo.RemoveLike("test\\d"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));

            ABDataCacheMongo.Item[] items = null;
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test1", "test1"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test2", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            items = dataCacheMongo.GetLike("test2");
            Assert.That(dataCacheMongo.RemoveId(items[0].Id), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.That(dataCacheMongo.Upsert("test2", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.That(dataCacheMongo.Upsert("test3", "test3"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("tesa4", "tesa4"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            items = dataCacheMongo.GetLike("test\\d");
            Assert.That(dataCacheMongo.RemoveId(items.Select(r => r.Id).Distinct().ToArray()), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Purge()
        {
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.That(dataCacheMongo.Upsert("test_101", "test1", (Nullable<DateTime>)DateTime.Now.AddDays(-1)), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_202", "test2"), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_312", "test2", (Nullable<DateTime>)DateTime.Now.AddDays(1)), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Upsert("test_103", "test1", (Nullable<DateTime>)DateTime.Now.AddDays(-1)), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            Assert.That(dataCacheMongo.Purge(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.That(dataCacheMongo.Truncate(), Is.EqualTo(true));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }
    }
}
