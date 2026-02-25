using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer;
using log4net;
using log4net.Config;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ServiceFactory
    {
        public UserService _us;
        public BoardService _bs;
        public TaskService _ts;

        public ServiceFactory()
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

            UserFacade uf = new UserFacade();
            _us = new UserService(uf);
            BoardFacade bf = new BoardFacade(uf);
            _bs = new BoardService(bf);
            _ts = new TaskService(bf);
        }
    }
}
