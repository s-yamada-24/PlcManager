using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace ConsoleApp1.Main.Model.PLC
{
    public class PLCManager
    {
        public static string Path { get; set; } = @"";

        public List<PLC> PLCs { get; set; } = new List<PLC>();

        [XmlIgnore]
        public Dictionary<string, PLC> DictionaryOfPLCs { get; set; } = new Dictionary<string, PLC>();
        [XmlIgnore]
        public ParameterManager ParameterManager { get; set; } = new ParameterManager();

        public void Initialize()
        {
            this.DictionaryOfPLCs.Clear();
            foreach (var _plc in this.PLCs)
            {
                _plc.Initialize(this);
                this.DictionaryOfPLCs.TryAdd(_plc.LogicalNumber.ToString(), _plc);
            }
        }

        public void Print()
        {
            foreach (var _plc in this.PLCs)
            {
                Console.WriteLine(_plc.IPAddress);
                foreach (var _plcSlave in _plc.PLCs)
                {
                    Console.WriteLine(_plcSlave.LogicalNumber.ToString());
                    foreach (var _req in _plcSlave.RequestManager.BatchReadRequests)
                    {
                        Console.WriteLine("Batch: " + _req.Group.StartAddress.ToString() + "～" + _req.Group.EndAddress.ToString());
                    }
                    foreach (var _req in _plcSlave.RequestManager.RandomReadRequests)
                    {
                        foreach (var _req1 in _req.Parameters)
                        {
                            Console.WriteLine("Random: " + _req1.Address);
                        }
                    }
                }
            }
        }

        public string GetValue(string plcName, string address, int size, RequestManager.eDataType dataType)
        {
            return "";
        }


        public PLC AppendMasterPLC(string name, int logicalNumber, string ipAddress, int port) 
        {
            var _newPLC = PLC.CreateMaster(name, logicalNumber, ipAddress, port);
            if (this.DictionaryOfPLCs.TryAdd(_newPLC.LogicalNumber.ToString(), _newPLC)) this.PLCs.Add(_newPLC);
            return _newPLC;
        }


        public PLC? GetPLC(string masterName, string slaveName = "")
        {
            if (this.DictionaryOfPLCs.TryGetValue(masterName, out var _plc))
            {
                if (slaveName == "")
                {
                    return _plc;
                }
                else
                {
                    if (_plc.DictionaryOfPLCs.TryGetValue(slaveName, out var _plcSlave)) return _plcSlave;
                }
            }
            return null;
        }

        public static PLCManager Load()
        {
            return new PLCManager();
        }
       
        
    }
}
