using log4net;
using log4net.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace LibCheck
{
    /// <summary>
    /// Interaktionslogik für "App.xaml"
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            // setup log4net
            ILoggerRepository repo = LogManager.GetRepository(Assembly.GetCallingAssembly());
            GlobalContext.Properties["LogPath"] = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            FileInfo fileInfo = new("log4net.config");
            log4net.Config.XmlConfigurator.Configure(repo, fileInfo);
        }
    }
}
