#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.DataCache.Mongo.Objects;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Driver.Builders;
using System.Text.RegularExpressions;

namespace AB.DataCache.Mongo
{
    public class ABDataCacheMongo
    {
        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string DataCachesCollectionName = "cac_datacaches";

        /// <summary>
        /// Mongo collection for the datachace
        /// </summary>
        private IMongoCollection<DataCaches> _dataCaches = null;

        /// <summary>
        /// Max key length
        /// </summary>
        public const int KeyLengthMax = 256;

        /// <summary>
        /// Check max value lenght
        /// </summary>
        public static bool CheckValueLengthMax = false;

        /// <summary>
        /// Max value length
        /// </summary>
        public const int ValueLengthMax = 4096;

        /// <summary>
        /// Default Expires
        /// </summary>
        public static Nullable<DateTime> DefaultExpires = null;

        /// <summary>
        /// Expires
        /// </summary>
        public Nullable<DateTime> Expires { get; set; }

        /// <summary>
        /// Item resource
        /// </summary>
        public class Item
        {
            public string Id { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public DateTime Datetime { get; set; }
            public Nullable<DateTime> Expires { get; set; }
        }

        /// <summary>
        /// constructor
        /// </summary>
        public ABDataCacheMongo()
        {
            Expires = DefaultExpires;
        }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="dataCachesString"></param>
#pragma warning disable
        public ABDataCacheMongo(string dataCachesString)
        {
            try
            {
                IMongoDatabase datacaches_database = new MongoClient(dataCachesString).GetDatabase(MongoUrl.Create(dataCachesString).DatabaseName);
                _dataCaches = datacaches_database.GetCollection<DataCaches>(DataCachesCollectionName);
                _dataCaches.Indexes.CreateOne(new CreateIndexModel<DataCaches>(
                    Builders<DataCaches>.IndexKeys.Ascending("datacaches_key"),
                    new CreateIndexOptions { Name = "datacaches_key" }));
            }
            catch
            { }
        }
#pragma warning enable

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <param name="upsertExpires"></param>
        /// <returns></returns>
        private static bool Upsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime, Nullable<DateTime> expires, bool upsertExpires)
        {
            bool ret = false;

            //validate input
            if (String.IsNullOrEmpty(key))
                return ret;
            if (key.Length > KeyLengthMax)
                return ret;
            if (!String.IsNullOrEmpty(value))
            {
                if (CheckValueLengthMax && value.Length > ValueLengthMax)
                    return ret;
            }

            if (upsertExpires)
            {
                dataCaches.ReplaceOne(
                    Builders<DataCaches>.Filter.Eq("datacaches_key", key),
                    new DataCaches()
                    {
                        datacaches_key = key,
                        datacaches_value = value,
                        datacaches_datetime = datetime,
                        datacaches_expires = expires
                    },
                    new ReplaceOptions { IsUpsert = true });
            }
            else
            {
                dataCaches.ReplaceOne(
                    Builders<DataCaches>.Filter.Eq("datacaches_key", key),
                    new DataCaches()
                    {
                        datacaches_key = key,
                        datacaches_value = value,
                        datacaches_datetime = datetime
                    },
                    new ReplaceOptions { IsUpsert = true });
            }

            ret = true;

            return ret;
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <param name="upsertExpires"></param>
        /// <returns></returns>
        private static bool TryUpsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime, Nullable<DateTime> expires, bool upsertExpires)
        {
            bool ret = false;

            try
            {
                ret = Upsert(dataCaches, key, value, datetime, expires, upsertExpires);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool Upsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            return Upsert(dataCaches, key, value, datetime, expires, true);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool TryUpsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            return TryUpsert(dataCaches, key, value, datetime, expires, true);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool Upsert(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            if (istry)
                return TryUpsert(dataCaches, key, value, datetime, expires);
            else
                return Upsert(dataCaches, key, value, datetime, expires);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public static bool Upsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime)
        {
            return Upsert(dataCaches, key, value, datetime, DefaultExpires, false);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public static bool TryUpsert(IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime)
        {
            return TryUpsert(dataCaches, key, value, datetime, DefaultExpires, false);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public static bool Upsert(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string value, DateTime datetime)
        {
            if (istry)
                return TryUpsert(dataCaches, key, value, datetime, DefaultExpires, false);
            else
                return Upsert(dataCaches, key, value, datetime, DefaultExpires, false);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public bool Upsert(string key, string value, DateTime datetime)
        {
            return Upsert(this._dataCaches, key, value, datetime, Expires, false);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public bool TryUpsert(string key, string value, DateTime datetime)
        {
            return TryUpsert(this._dataCaches, key, value, datetime, Expires, false);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <returns></returns>
        public bool Upsert(bool istry, string key, string value, DateTime datetime)
        {
            if (istry)
                return TryUpsert(key, value, datetime);
            else
                return Upsert(key, value, datetime);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool Upsert(string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            return Upsert(this._dataCaches, key, value, datetime, expires, true);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool TryUpsert(string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            return TryUpsert(this._dataCaches, key, value, datetime, expires, true);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="datetime"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool Upsert(bool istry, string key, string value, DateTime datetime, Nullable<DateTime> expires)
        {
            if (istry)
                return TryUpsert(key, value, datetime, expires);
            else
                return Upsert(key, value, datetime, expires);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool Upsert(IMongoCollection<DataCaches> dataCaches, string key, string value, Nullable<DateTime> expires)
        {
            return Upsert(dataCaches, key, value, DateTime.UtcNow, expires, true);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool TryUpsert(IMongoCollection<DataCaches> dataCaches, string key, string value, Nullable<DateTime> expires)
        {
            return TryUpsert(dataCaches, key, value, DateTime.UtcNow, expires, true);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public static bool Upsert(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string value, Nullable<DateTime> expires)
        {
            if (istry)
                return TryUpsert(dataCaches, key, value, expires);
            else
                return Upsert(dataCaches, key, value, expires);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool Upsert(IMongoCollection<DataCaches> dataCaches, string key, string value)
        {
            return Upsert(dataCaches, key, value, DateTime.UtcNow, DefaultExpires, false);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TryUpsert(IMongoCollection<DataCaches> dataCaches, string key, string value)
        {
            return TryUpsert(dataCaches, key, value, DateTime.UtcNow, DefaultExpires, false);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool Upsert(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string value)
        {
            if (istry)
                return TryUpsert(dataCaches, key, value);
            else
                return Upsert(dataCaches, key, value);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Upsert(string key, string value)
        {
            return Upsert(this._dataCaches, key, value, DateTime.UtcNow, Expires, false);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool TryUpsert(string key, string value)
        {
            return TryUpsert(this._dataCaches, key, value, DateTime.UtcNow, Expires, false);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Upsert(bool istry, string key, string value)
        {
            if (istry)
                return TryUpsert(key, value);
            else
                return Upsert(key, value);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool Upsert(string key, string value, Nullable<DateTime> expires)
        {
            return Upsert(this._dataCaches, key, value, DateTime.UtcNow, expires, true);
        }

        /// <summary>
        /// Upsert a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool TryUpsert(string key, string value, Nullable<DateTime> expires)
        {
            return TryUpsert(this._dataCaches, key, value, DateTime.UtcNow, expires, true);
        }

        /// <summary>
        /// Upsert a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expires"></param>
        /// <returns></returns>
        public bool Upsert(bool istry, string key, string value, Nullable<DateTime> expires)
        {
            if (istry)
                return TryUpsert(key, value, expires);
            else
                return Upsert(key, value, expires);
        }

        /// <summary>
        /// Get values found from key and value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="likesearch"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        private static Item[] GetMany(IMongoCollection<DataCaches> dataCaches, string key, string valuelike, bool likesearch, Nullable<bool> orderasc, ref bool isfound)
        {
            Item[] ret = new Item[] { };
            isfound = false;

            //validate input
            if (String.IsNullOrEmpty(key))
                return ret;
            if (!likesearch)
            {
                if (key.Length > KeyLengthMax)
                    return ret;
            }

            if (dataCaches == null)
                return ret;

            IEnumerable<DataCaches> items = Enumerable.Empty<DataCaches>();
            var filterBuilder = Builders<DataCaches>.Filter;
            var sortBuilder = Builders<DataCaches>.Sort;
            IFindFluent<DataCaches, DataCaches> datacachest = null;
            if (likesearch)
            {
                if (String.IsNullOrEmpty(valuelike))
                {
                    if (orderasc == null)
                    {
                        datacachest = dataCaches.Find(filterBuilder.Regex("datacaches_key", BsonRegularExpression.Create(new Regex(key))));
                    }
                    else
                    {
                        if ((bool)orderasc)
                        {
                            datacachest = dataCaches.Find(filterBuilder.Regex("datacaches_key", BsonRegularExpression.Create(new Regex(key)))).Sort(sortBuilder.Ascending("datacaches_datetime"));
                        }
                        else
                        {
                            datacachest = dataCaches.Find(filterBuilder.Regex("datacaches_key", BsonRegularExpression.Create(new Regex(key)))).Sort(sortBuilder.Descending("datacaches_datetime"));
                        }
                    }
                }
                else
                {
                    if (orderasc == null)
                    {
                        datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                            Query.Matches("datacaches_key", BsonRegularExpression.Create(new Regex(key))),
                            Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) }));
                    }
                    else
                    {
                        if ((bool)orderasc)
                        {
                            datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                                Query.Matches("datacaches_key", BsonRegularExpression.Create(new Regex(key))),
                                Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) })).SetSortOrder(SortBy.Ascending("datacaches_datetime"));
                        }
                        else
                        {
                            datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                                Query.Matches("datacaches_key", BsonRegularExpression.Create(new Regex(key))),
                                Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) })).SetSortOrder(SortBy.Descending("datacaches_datetime"));
                        }
                    }
                }
            }
            else
            {
                if (String.IsNullOrEmpty(valuelike))
                {
                    if (orderasc == null)
                    {
                        datacachest = dataCaches.Find(Query.EQ("datacaches_key", key));
                    }
                    else
                    {
                        if ((bool)orderasc)
                        {
                            datacachest = dataCaches.Find(Query.EQ("datacaches_key", key)).SetSortOrder(SortBy.Ascending("datacaches_datetime"));
                        }
                        else
                        {
                            datacachest = dataCaches.Find(Query.EQ("datacaches_key", key)).SetSortOrder(SortBy.Descending("datacaches_datetime"));
                        }
                    }
                }
                else
                {
                    if (orderasc == null)
                    {
                        datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                            Query.EQ("datacaches_key", key),
                            Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) }));
                    }
                    else
                    {
                        if ((bool)orderasc)
                        {
                            datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                                Query.EQ("datacaches_key", key),
                                Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) })).SetSortOrder(SortBy.Ascending("datacaches_datetime"));
                        }
                        else
                        {
                            datacachest = dataCaches.Find(Query.And(new IMongoQuery[] {
                                Query.EQ("datacaches_key", key),
                                Query.Matches("datacaches_value", BsonRegularExpression.Create(new Regex(valuelike))) })).SetSortOrder(SortBy.Descending("datacaches_datetime"));
                        }
                    }
                }
            }
            items = datacachest.ToList<DataCaches>();

            if (items.Count() > 0)
                isfound = true;

            //load return
            foreach (DataCaches item in items)
            {
                ret = ret.Concat(new Item[] {
                        new Item()
                        {
                            Id = item._id.ToString(),
                                        Key = item.datacaches_key,
                                        Value = item.datacaches_value,
                                        Datetime = item.datacaches_datetime,
                                        Expires = item.datacaches_expires
                        }
                    }).ToArray();
            }

            return ret;
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="likesearch"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        private static Item[] GetMany(IMongoCollection<DataCaches> dataCaches, string key, bool likesearch, Nullable<bool> orderasc, ref bool isfound)
        {
            return GetMany(dataCaches, key, null, likesearch, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key and value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="likesearch"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        private static Item[] TryGetMany(IMongoCollection<DataCaches> dataCaches, string key, string valuelike, bool likesearch, Nullable<bool> orderasc, ref bool isfound)
        {
            Item[] ret = new Item[] { };
            isfound = false;

            try
            {
                ret = TryGetMany(dataCaches, key, valuelike, likesearch, orderasc, ref isfound);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="likesearch"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        private static Item[] TryGetMany(IMongoCollection<DataCaches> dataCaches, string key, bool likesearch, Nullable<bool> orderasc, ref bool isfound)
        {
            return TryGetMany(dataCaches, key, null, likesearch, orderasc, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string Get(IMongoCollection<DataCaches> dataCaches, string key, ref bool isfound)
        {
            Item[] values = GetMany(dataCaches, key, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string Get(IMongoCollection<DataCaches> dataCaches, string key, string valuelike, ref bool isfound)
        {
            Item[] values = GetMany(dataCaches, key, valuelike, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string TryGet(IMongoCollection<DataCaches> dataCaches, string key, ref bool isfound)
        {
            Item[] values = TryGetMany(dataCaches, key, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string TryGet(IMongoCollection<DataCaches> dataCaches, string key, string valuelike, ref bool isfound)
        {
            Item[] values = TryGetMany(dataCaches, key, valuelike, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string Get(bool istry, IMongoCollection<DataCaches> dataCaches, string key, ref bool isfound)
        {
            if (istry)
                return TryGet(dataCaches, key, ref isfound);
            else
                return Get(dataCaches, key, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static string Get(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string valuelike, ref bool isfound)
        {
            if (istry)
                return TryGet(dataCaches, key, valuelike, ref isfound);
            else
                return Get(dataCaches, key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(IMongoCollection<DataCaches> dataCaches, string key)
        {
            bool isfound = false;
            Item[] values = GetMany(dataCaches, key, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static string Get(IMongoCollection<DataCaches> dataCaches, string key, string valuelike)
        {
            bool isfound = false;
            Item[] values = GetMany(dataCaches, key, valuelike, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string TryGet(IMongoCollection<DataCaches> dataCaches, string key)
        {
            bool isfound = false;
            Item[] values = TryGetMany(dataCaches, key, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static string TryGet(IMongoCollection<DataCaches> dataCaches, string key, string valuelike)
        {
            bool isfound = false;
            Item[] values = TryGetMany(dataCaches, key, valuelike, false, null, ref isfound);
            return (isfound && values.Length > 0 ? values[0].Value : null);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string Get(bool istry, IMongoCollection<DataCaches> dataCaches, string key)
        {
            if (istry)
                return TryGet(dataCaches, key);
            else
                return Get(dataCaches, key);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static string Get(bool istry, IMongoCollection<DataCaches> dataCaches, string key, string valuelike)
        {
            if (istry)
                return TryGet(dataCaches, key, valuelike);
            else
                return Get(dataCaches, key, valuelike);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string Get(string key, ref bool isfound)
        {
            return Get(this._dataCaches, key, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string Get(string key, string valuelike, ref bool isfound)
        {
            return Get(this._dataCaches, key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string TryGet(string key, ref bool isfound)
        {
            return TryGet(this._dataCaches, key, ref isfound);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string TryGet(string key, string valuelike, ref bool isfound)
        {
            return TryGet(this._dataCaches, key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string Get(bool istry, string key, ref bool isfound)
        {
            if (istry)
                return TryGet(key, ref isfound);
            else
                return Get(key, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public string Get(bool istry, string key, string valuelike, ref bool isfound)
        {
            if (istry)
                return TryGet(key, valuelike, ref isfound);
            else
                return Get(key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(string key)
        {
            bool isfound = false;
            return Get(this._dataCaches, key, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public string Get(string key, string valuelike)
        {
            bool isfound = false;
            return Get(this._dataCaches, key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string TryGet(string key)
        {
            bool isfound = false;
            return TryGet(this._dataCaches, key, ref isfound);
        }

        /// <summary>
        /// Get a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public string TryGet(string key, string valuelike)
        {
            bool isfound = false;
            return TryGet(this._dataCaches, key, valuelike, ref isfound);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public string Get(bool istry, string key)
        {
            if (istry)
                return TryGet(key);
            else
                return Get(key);
        }

        /// <summary>
        /// Get a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public string Get(bool istry, string key, string valuelike)
        {
            if (istry)
                return TryGet(key, valuelike);
            else
                return Get(key, valuelike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike, bool orderasc, ref bool isfound)
        {
            return GetMany(dataCaches, keylike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            return GetMany(dataCaches, keylike, valuelike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike, bool orderasc, ref bool isfound)
        {
            return TryGetMany(dataCaches, keylike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            return TryGetMany(dataCaches, keylike, valuelike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike, bool orderasc, ref bool isfound)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike, orderasc, ref isfound);
            else
                return GetLike(dataCaches, keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike, valuelike, orderasc, ref isfound);
            else
                return GetLike(dataCaches, keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike)
        {
            bool isfound = false;
            return GetMany(dataCaches, keylike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike, string valuelike)
        {
            bool isfound = false;
            return GetMany(dataCaches, keylike, valuelike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike)
        {
            bool isfound = false;
            return TryGetMany(dataCaches, keylike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike, string valuelike)
        {
            bool isfound = false;
            return TryGetMany(dataCaches, keylike, valuelike, true, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike)
        {
            if (istry)
                return TryGetLike(dataCaches, orderasc, keylike);
            else
                return GetLike(dataCaches, orderasc, keylike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="orderasc"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, bool orderasc, string keylike, string valuelike)
        {
            if (istry)
                return TryGetLike(dataCaches, orderasc, keylike, valuelike);
            else
                return GetLike(dataCaches, orderasc, keylike, valuelike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, bool orderasc, ref bool isfound)
        {
            return GetLike(this._dataCaches, keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            return GetLike(this._dataCaches, keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, bool orderasc, ref bool isfound)
        {
            return TryGetLike(this._dataCaches, keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            return TryGetLike(this._dataCaches, keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, bool orderasc, ref bool isfound)
        {
            if (istry)
                return TryGetLike(keylike, orderasc, ref isfound);
            else
                return GetLike(keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, string valuelike, bool orderasc, ref bool isfound)
        {
            if (istry)
                return TryGetLike(keylike, valuelike, orderasc, ref isfound);
            else
                return GetLike(keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, bool orderasc)
        {
            bool isfound = false;
            return GetLike(this._dataCaches, keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, string valuelike, bool orderasc)
        {
            bool isfound = false;
            return GetLike(this._dataCaches, keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, bool orderasc)
        {
            bool isfound = false;
            return TryGetLike(this._dataCaches, keylike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, string valuelike, bool orderasc)
        {
            bool isfound = false;
            return TryGetLike(this._dataCaches, keylike, valuelike, orderasc, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, bool orderasc)
        {
            if (istry)
                return TryGetLike(keylike, orderasc);
            else
                return GetLike(keylike, orderasc);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="orderasc"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, string valuelike, bool orderasc)
        {
            if (istry)
                return TryGetLike(keylike, valuelike, orderasc);
            else
                return GetLike(keylike, valuelike, orderasc);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike, ref bool isfound)
        {
            return GetMany(dataCaches, keylike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, ref bool isfound)
        {
            return GetMany(dataCaches, keylike, valuelike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike, ref bool isfound)
        {
            return TryGetMany(dataCaches, keylike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, ref bool isfound)
        {
            return TryGetMany(dataCaches, keylike, valuelike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike, ref bool isfound)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike, ref isfound);
            else
                return GetLike(dataCaches, keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike, ref bool isfound)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike, valuelike, ref isfound);
            else
                return GetLike(dataCaches, keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            bool isfound = false;
            return GetMany(dataCaches, keylike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] GetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike)
        {
            bool isfound = false;
            return GetMany(dataCaches, keylike, valuelike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            bool isfound = false;
            return TryGetMany(dataCaches, keylike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] TryGetLike(IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike)
        {
            bool isfound = false;
            return TryGetMany(dataCaches, keylike, valuelike, true, null, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike);
            else
                return GetLike(dataCaches, keylike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public static Item[] GetLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike, string valuelike)
        {
            if (istry)
                return TryGetLike(dataCaches, keylike, valuelike);
            else
                return GetLike(dataCaches, keylike, valuelike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, ref bool isfound)
        {
            return GetLike(this._dataCaches, keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, string valuelike, ref bool isfound)
        {
            return GetLike(this._dataCaches, keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, ref bool isfound)
        {
            return TryGetLike(this._dataCaches, keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, string valuelike, ref bool isfound)
        {
            return TryGetLike(this._dataCaches, keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, ref bool isfound)
        {
            if (istry)
                return TryGetLike(keylike, ref isfound);
            else
                return GetLike(keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <param name="isfound"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, string valuelike, ref bool isfound)
        {
            if (istry)
                return TryGetLike(keylike, valuelike, ref isfound);
            else
                return GetLike(keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike)
        {
            bool isfound = false;
            return GetLike(this._dataCaches, keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public Item[] GetLike(string keylike, string valuelike)
        {
            bool isfound = false;
            return GetLike(this._dataCaches, keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike)
        {
            bool isfound = false;
            return TryGetLike(this._dataCaches, keylike, ref isfound);
        }

        /// <summary>
        /// Get values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public Item[] TryGetLike(string keylike, string valuelike)
        {
            bool isfound = false;
            return TryGetLike(this._dataCaches, keylike, valuelike, ref isfound);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike)
        {
            if (istry)
                return TryGetLike(keylike);
            else
                return GetLike(keylike);
        }

        /// <summary>
        /// Get values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <param name="valuelike"></param>
        /// <returns></returns>
        public Item[] GetLike(bool istry, string keylike, string valuelike)
        {
            if (istry)
                return TryGetLike(keylike, valuelike);
            else
                return GetLike(keylike, valuelike);
        }

        /// <summary>
        /// Remove values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="likesearch"></param>
        /// <returns></returns>
        private static bool RemoveMany(IMongoCollection<DataCaches> dataCaches, string key, bool likesearch)
        {
            bool ret = false;

            //validate input
            if (String.IsNullOrEmpty(key))
                return ret;
            if (!likesearch)
            {
                if (key.Length > KeyLengthMax)
                    return ret;
            }

            if (dataCaches == null)
                return ret;

            if (likesearch)
                dataCaches.DeleteMany(Builders<DataCaches>.Filter.Regex("datacaches_key", BsonRegularExpression.Create(new Regex(key))));
            else
                dataCaches.DeleteMany(Builders<DataCaches>.Filter.Eq("datacaches_key", key));

            ret = true;

            return ret;
        }

        /// <summary>
        /// Remove values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <param name="likesearch"></param>
        /// <returns></returns>
        private static bool TryRemoveMany(IMongoCollection<DataCaches> dataCaches, string key, bool likesearch)
        {
            bool ret = false;

            try
            {
                ret = RemoveMany(dataCaches, key, likesearch);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Remove a key value
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool Remove(IMongoCollection<DataCaches> dataCaches, string key)
        {
            return RemoveMany(dataCaches, key, false);
        }

        /// <summary>
        /// Remove a key value, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool TryRemove(IMongoCollection<DataCaches> dataCaches, string key)
        {
            return TryRemoveMany(dataCaches, key, false);
        }

        /// <summary>
        /// Remove a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool Remove(bool istry, IMongoCollection<DataCaches> dataCaches, string key)
        {
            if (istry)
                return TryRemove(dataCaches, key);
            else
                return Remove(dataCaches, key);
        }

        /// <summary>
        /// Remove a key value
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(string key)
        {
            return Remove(this._dataCaches, key);
        }

        /// <summary>
        /// Remove a key value, catch all exceptions
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool TryRemove(string key)
        {
            return TryRemove(this._dataCaches, key);
        }

        /// <summary>
        /// Remove a key value
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool Remove(bool istry, string key)
        {
            if (istry)
                return TryRemove(key);
            else
                return Remove(key);
        }

        /// <summary>
        /// Remove values found from key
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static bool RemoveLike(IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            return RemoveMany(dataCaches, keylike, true);
        }

        /// <summary>
        /// Remove values found from key, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static bool TryRemoveLike(IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            return TryRemoveMany(dataCaches, keylike, true);
        }

        /// <summary>
        /// Remove values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public static bool RemoveLike(bool istry, IMongoCollection<DataCaches> dataCaches, string keylike)
        {
            if (istry)
                return TryRemoveLike(dataCaches, keylike);
            else
                return RemoveLike(dataCaches, keylike);
        }

        /// <summary>
        /// Remove values found from key
        /// </summary>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public bool RemoveLike(string keylike)
        {
            return RemoveLike(this._dataCaches, keylike);
        }

        /// <summary>
        /// Remove values found from key, catch all exceptions
        /// </summary>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public bool TryRemoveLike(string keylike)
        {
            return TryRemoveLike(this._dataCaches, keylike);
        }

        /// <summary>
        /// Remove values found from key
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="keylike"></param>
        /// <returns></returns>
        public bool RemoveLike(bool istry, string keylike)
        {
            if (istry)
                return TryRemoveLike(keylike);
            else
                return RemoveLike(keylike);
        }

        /// <summary>
        /// Remove values found from ids
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static bool RemoveId(IMongoCollection<DataCaches> dataCaches, string[] ids)
        {
            bool ret = false;

            //validate input
            if (ids == null || ids.Count() == 0)
                return ret;

            if (dataCaches == null)
                return ret;

            ObjectId[] objectIds = ids.Select(id => new ObjectId(id)).ToArray();
            dataCaches.DeleteMany(Builders<DataCaches>.Filter.In(item => item._id, objectIds));

            ret = true;

            return ret;
        }

        /// <summary>
        /// Remove values found from ids, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static bool TryRemoveId(IMongoCollection<DataCaches> dataCaches, string[] ids)
        {
            bool ret = false;

            try
            {
                ret = RemoveId(dataCaches, ids);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Remove values found from ids
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public static bool RemoveId(bool istry, IMongoCollection<DataCaches> dataCaches, string[] ids)
        {
            if (istry)
                return TryRemoveId(dataCaches, ids);
            else
                return RemoveId(dataCaches, ids);
        }

        /// <summary>
        /// Remove values found from ids
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public bool RemoveId(string[] ids)
        {
            return RemoveId(this._dataCaches, ids);
        }

        /// <summary>
        /// Remove values found from ids, catch all exceptions
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public bool TryRemoveId(string[] ids)
        {
            return TryRemoveId(this._dataCaches, ids);
        }

        /// <summary>
        /// Remove values found from ids
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public bool RemoveId(bool istry, string[] ids)
        {
            if (istry)
                return TryRemoveId(ids);
            else
                return RemoveId(ids);
        }

        /// <summary>
        /// Remove values found from id
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool RemoveId(IMongoCollection<DataCaches> dataCaches, string id)
        {
            return RemoveId(dataCaches, new string[] { id });
        }

        /// <summary>
        /// Remove values found from id, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool TryRemoveId(IMongoCollection<DataCaches> dataCaches, string id)
        {
            return TryRemoveId(dataCaches, new string[] { id });
        }

        /// <summary>
        /// Remove values found from id
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static bool RemoveId(bool istry, IMongoCollection<DataCaches> dataCaches, string id)
        {
            if (istry)
                return TryRemove(dataCaches, id);
            else
                return Remove(dataCaches, id);
        }

        /// <summary>
        /// Remove values found from id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool RemoveId(string id)
        {
            return RemoveId(this._dataCaches, new string[] { id });
        }

        /// <summary>
        /// Remove values found from id, catch all exceptions
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool TryRemoveId(string id)
        {
            return TryRemoveId(this._dataCaches, new string[] { id });
        }

        /// <summary>
        /// Remove values found from id
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool RemoveId(bool istry, string id)
        {
            if (istry)
                return TryRemove(id);
            else
                return Remove(id);
        }

        /// <summary>
        /// Remove expired records
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool Purge(IMongoCollection<DataCaches> dataCaches)
        {
            bool ret = false;

            if (dataCaches == null)
                return ret;

            dataCaches.DeleteMany(Builders<DataCaches>.Filter.Lt(item => item.datacaches_expires, DateTime.UtcNow));

            ret = true;

            return ret;
        }

        /// <summary>
        /// Remove expired records, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool TryPurge(IMongoCollection<DataCaches> dataCaches)
        {
            bool ret = false;

            try
            {
                ret = Purge(dataCaches);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Remove expired records
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool Purge(bool istry, IMongoCollection<DataCaches> dataCaches)
        {
            if (istry)
                return TryPurge(dataCaches);
            else
                return Purge(dataCaches);
        }

        /// <summary>
        /// Remove expired records
        /// </summary>
        /// <returns></returns>
        public bool Purge()
        {
            return Purge(this._dataCaches);
        }

        /// <summary>
        /// Remove expired records, catch all exceptions
        /// </summary>
        /// <returns></returns>
        public bool TryPurge()
        {
            return TryPurge(this._dataCaches);
        }

        /// <summary>
        /// Remove expired records
        /// </summary>
        /// <param name="istry"></param>
        /// <returns></returns>
        public bool Purge(bool istry)
        {
            if (istry)
                return TryPurge();
            else
                return Purge();
        }

        /// <summary>
        /// Remove all cache records
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool Truncate(IMongoCollection<DataCaches> dataCaches)
        {
            bool ret = false;

            if (dataCaches == null)
                return ret;

            dataCaches.DeleteMany(Builders<DataCaches>.Filter.Empty);

            ret = true;

            return ret;
        }

        /// <summary>
        /// Remove all cache records, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool TryTruncate(IMongoCollection<DataCaches> dataCaches)
        {
            bool ret = false;

            try
            {
                ret = Truncate(dataCaches);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Remove all cache records
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static bool Truncate(bool istry, IMongoCollection<DataCaches> dataCaches)
        {
            if (istry)
                return TryTruncate(dataCaches);
            else
                return Truncate(dataCaches);
        }

        /// <summary>
        /// Remove all cache records
        /// </summary>
        /// <returns></returns>
        public bool Truncate()
        {
            return Truncate(this._dataCaches);
        }

        /// <summary>
        /// Remove all cache records, catch all exceptions
        /// </summary>
        /// <returns></returns>
        public bool TryTruncate()
        {
            return TryTruncate(this._dataCaches);
        }

        /// <summary>
        /// Remove all cache records
        /// </summary>
        /// <param name="istry"></param>
        /// <returns></returns>
        public bool Truncate(bool istry)
        {
            if (istry)
                return TryTruncate();
            else
                return Truncate();
        }

        /// <summary>
        /// Count records
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static long Count(IMongoCollection<DataCaches> dataCaches)
        {
            long ret = -1;

            if (dataCaches == null)
                return ret;

            ret = dataCaches.CountDocuments(Builders<DataCaches>.Filter.Empty);

            return ret;
        }

        /// <summary>
        /// Count records, catch all exceptions
        /// </summary>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static long TryCount(IMongoCollection<DataCaches> dataCaches)
        {
            long ret = -1;

            try
            {
                ret = Count(dataCaches);
            }
            catch
            { }

            return ret;
        }

        /// <summary>
        /// Count records
        /// </summary>
        /// <param name="istry"></param>
        /// <param name="dataCaches"></param>
        /// <returns></returns>
        public static long Count(bool istry, IMongoCollection<DataCaches> dataCaches)
        {
            if (istry)
                return TryCount(dataCaches);
            else
                return Count(dataCaches);
        }

        /// <summary>
        /// Count records
        /// </summary>
        /// <returns></returns>
        public long Count()
        {
            return Count(this._dataCaches);
        }

        /// <summary>
        /// Count records, catch all exceptions
        /// </summary>
        /// <returns></returns>
        public long TryCount()
        {
            return TryCount(this._dataCaches);
        }

        /// <summary>
        /// Count records
        /// </summary>
        /// <param name="istry"></param>
        /// <returns></returns>
        public long Count(bool istry)
        {
            if (istry)
                return TryCount();
            else
                return Count();
        }

    }
}
