using NUnit.Framework;
using System;
using System.Configuration;
using System.Linq;

namespace AB.DataCache.Mongo.Test
{
    [TestFixture]
    public partial class ABDataCacheMongoTest
    {
        ABDataCacheMongo dataCacheMongo = null;

        public ABDataCacheMongoTest()
        {
            dataCacheMongo = new ABDataCacheMongo(ConfigurationManager.AppSettings["datacachemongoConnectionString"]);

            Assert.IsTrue(dataCacheMongo.Truncate());
        }

        [Test]
        public void Count()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(-1));
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test"));
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Truncate()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test"));
            Assert.IsTrue(dataCacheMongo.Upsert("test2", "test"));
            Assert.That(dataCacheMongo.Count(), Is.Not.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Upsert()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test"));
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test2"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.IsTrue(dataCacheMongo.Upsert("test2", "test"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Get()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test"));
            Assert.That(dataCacheMongo.Get("test"), Is.EqualTo("test"));
            Assert.That(dataCacheMongo.Get("test", ".est2"), Is.EqualTo(null));
            Assert.That(dataCacheMongo.Get("test", ".es*"), Is.EqualTo("test"));
            Assert.IsTrue(dataCacheMongo.Upsert("test", "test2"));
            Assert.That(dataCacheMongo.Get("test"), Is.EqualTo("test2"));
            Assert.That(dataCacheMongo.Get("test", ".es*"), Is.EqualTo("test2"));
            Assert.That(dataCacheMongo.Get("test", ".est2"), Is.EqualTo("test2"));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void GetLike()
        {
            bool isfound = false;
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test_101", "test1"));
            Assert.IsTrue(dataCacheMongo.Upsert("test_202", "test2"));
            Assert.IsTrue(dataCacheMongo.Upsert("test_312", "test2"));
            Assert.That(dataCacheMongo.Get("test", ref isfound), Is.EqualTo(null));
            Assert.IsFalse(isfound);
            Assert.That(dataCacheMongo.Get("test_101", ref isfound), Is.EqualTo("test1"));
            Assert.IsTrue(isfound);
            Assert.That(dataCacheMongo.GetLike("test_*").Length, Is.EqualTo(3));
            Assert.That(dataCacheMongo.GetLike("test_.0.").Length, Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void GetLikeOrder()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test_101", "test1", DateTime.Now.AddDays(-1)));
            Assert.IsTrue(dataCacheMongo.Upsert("test_202", "test2", DateTime.Now));
            Assert.IsTrue(dataCacheMongo.Upsert("test_312", "test3", DateTime.Now.AddDays(1)));
            Assert.That(dataCacheMongo.GetLike("test_*", true)[0].Value, Is.EqualTo("test1"));
            Assert.That(dataCacheMongo.GetLike("test_*", false)[0].Value, Is.EqualTo("test3"));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Remove()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test1", "test1"));
            Assert.IsTrue(dataCacheMongo.Upsert("test2", "test2"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Remove("test3"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Upsert("test3", "test3"));
            Assert.IsTrue(dataCacheMongo.Upsert("tesa4", "tesa4"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            Assert.IsTrue(dataCacheMongo.RemoveLike("test\\d"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));

            ABDataCacheMongo.Item[] items = null;
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test1", "test1"));
            Assert.IsTrue(dataCacheMongo.Upsert("test2", "test2"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            items = dataCacheMongo.GetLike("test2");
            Assert.IsTrue(dataCacheMongo.RemoveId(items[0].Id));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.IsTrue(dataCacheMongo.Upsert("test2", "test2"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Upsert("test3", "test3"));
            Assert.IsTrue(dataCacheMongo.Upsert("tesa4", "tesa4"));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            items = dataCacheMongo.GetLike("test\\d");
            Assert.IsTrue(dataCacheMongo.RemoveId(items.Select(r => r.Id).Distinct().ToArray()));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(1));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }

        [Test]
        public void Purge()
        {
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
            Assert.IsTrue(dataCacheMongo.Upsert("test_101", "test1", (Nullable<DateTime>)DateTime.Now.AddDays(-1)));
            Assert.IsTrue(dataCacheMongo.Upsert("test_202", "test2"));
            Assert.IsTrue(dataCacheMongo.Upsert("test_312", "test2", (Nullable<DateTime>)DateTime.Now.AddDays(1)));
            Assert.IsTrue(dataCacheMongo.Upsert("test_103", "test1", (Nullable<DateTime>)DateTime.Now.AddDays(-1)));
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(4));
            Assert.That(dataCacheMongo.Purge());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(2));
            Assert.IsTrue(dataCacheMongo.Truncate());
            Assert.That(dataCacheMongo.Count(), Is.EqualTo(0));
        }
    }
}
