#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using NCrontab;
using System;
using System.Configuration;
using System.IO;

namespace AB.DataCache.Mongo.Service
{
    class ServiceWorker
    {
        private readonly log4net.ILog log = null;

        private DateTime nextOccurrence = DateTime.Now;
        private string cronTab = "";

        private readonly string datacachemongoConnectionString = null;

        private ABDataCacheMongo dataCacheMongo = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            cronTab = ConfigurationManager.AppSettings["CronTab"];

            datacachemongoConnectionString = ConfigurationManager.AppSettings["datacachemongoConnectionString"];
            dataCacheMongo = new ABDataCacheMongo(datacachemongoConnectionString);
        }

        public void Do()
        {
            if (nextOccurrence < DateTime.Now || nextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(cronTab);
                nextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                log.Info("starting");

                dataCacheMongo.TryPurge();

                log.Info("ends");
            }
        }

    }
}