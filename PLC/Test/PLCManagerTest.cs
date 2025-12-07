using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Main.Model.PLC.Test
{
    public class PLCManagerTest
    {
        public static void Run()
        {
            var _plcManager = PLCManager.Load();

            var _plc1 = _plcManager.AppendMasterPLC("A", 100, "192.168.0.1", 502);
            var _plc1_1 = _plc1.AppendSlavePLC("A-1", 104, 1, 4);
            _plc1_1.AppendRequestSetting("D", "9000", 2, RequestManager.eDataType.String);
            _plc1_1.AppendRequestSetting("D", "9010", 20, RequestManager.eDataType.String);
            _plc1_1.AppendRequestSetting("ZR", "100", 20, RequestManager.eDataType.String);
            _plc1_1.AppendRequestSetting("ZR", "120", 20, RequestManager.eDataType.String);
            _plc1_1.AppendRequestSetting("ZR", "520", 20, RequestManager.eDataType.String);
            _plc1_1.AppendRequestSetting("Y", "1EC", 1, RequestManager.eDataType.Bit);
            _plc1_1.AppendRequestSetting("Y", "100", 1, RequestManager.eDataType.Bit);
            _plc1_1.AppendRequestSetting("Y", "102", 1, RequestManager.eDataType.Bit);
            _plc1_1.AppendRequestSetting("Y", "103", 1, RequestManager.eDataType.Bit);

            var _plc1_2 = _plc1.AppendSlavePLC("A-2", 105, 1, 5);
            _plc1_2.AppendRequestSetting("D", "9000", 2, RequestManager.eDataType.String);
            _plc1_2.AppendRequestSetting("D", "9010", 20, RequestManager.eDataType.String);
            _plc1_2.AppendRequestSetting("ZR", "100", 20, RequestManager.eDataType.String);
            _plc1_2.AppendRequestSetting("ZR", "120", 20, RequestManager.eDataType.String);
            _plc1_2.AppendRequestSetting("ZR", "520", 20, RequestManager.eDataType.String);
            _plc1_2.AppendRequestSetting("Y", "1EC", 1, RequestManager.eDataType.Bit);
            _plc1_2.AppendRequestSetting("Y", "100", 1, RequestManager.eDataType.Bit);
            _plc1_2.AppendRequestSetting("Y", "102", 1, RequestManager.eDataType.Bit);
            _plc1_2.AppendRequestSetting("Y", "103", 1, RequestManager.eDataType.Bit);



            _plcManager.Initialize();
            _plcManager.Print();
        }
    }
}
