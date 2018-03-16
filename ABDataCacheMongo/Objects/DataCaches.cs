#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace AB.DataCache.Mongo.Objects
{
    /// <summary>
    /// DataCaches record
    /// </summary>
    public class DataCaches
    {
        [BsonIgnoreIfDefault]
        public ObjectId _id { get; set; }

        public string _idstring { get; set; }

        public string datacaches_key { get; set; }
        public string datacaches_value { get; set; }
        public DateTime datacaches_datetime { get; set; }
        public Nullable<DateTime> datacaches_expires { get; set; }
    }
}
