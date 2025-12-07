using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static ConsoleApp1.Main.Model.PLC.RequestManager;

namespace ConsoleApp1.Main.Model.PLC
{
    public class PLC
    {
        public enum eMode
        {
            None,
            Master,
            Slave
        }


        public eMode Mode { get; set; } = eMode.None;
        public string Name { get; set; } = "";
        public int LogicalNumber { get; set; } = 0;
        public string IPAddress { get; set; } = "";
        public int Port { get; set; } = 0;
        public int NetworkNumber { get; set; } = 0;
        public int PcNumber { get; set; } = 0;

        [XmlIgnore]
        public PLCManager? PLCManager { get; set; }
        [XmlIgnore]
        public PLC? MasterPLC { get; set; }
        public List<PLC> PLCs { get; set; } = new List<PLC>();
        [XmlIgnore]
        public Dictionary<string, PLC> DictionaryOfPLCs { get; set; } = new Dictionary<string, PLC>();
        public RequestManager RequestManager { get; set; } = new RequestManager();



        public void Initialize(PLCManager plcManager)
        {
            #region 自要素の初期化
            this.PLCManager = plcManager;
            this.DictionaryOfPLCs.Clear();
            this.RequestManager.Initialize(this);
            this.PLCManager.ParameterManager.AppendParameters(this.RequestManager);
            #endregion

            #region 子要素の初期化
            foreach (var _plc in this.PLCs)
            {
                _plc.PLCManager = plcManager;
                _plc.MasterPLC = this;
                this.DictionaryOfPLCs.TryAdd(_plc.LogicalNumber.ToString(), _plc);
                _plc.RequestManager.Initialize(_plc);
                _plc.PLCManager.ParameterManager.AppendParameters(_plc.RequestManager);
            }
            #endregion
        }

        public void Update()
        {
            if (this.Mode == eMode.Master)
            {
                //TCP Connection

                this.RequestManager.BatchReadRequests.ForEach(r => r.UpdateValues());
                this.RequestManager.RandomReadRequests.ForEach(r => r.UpdateValues());

                foreach (var _plc in this.PLCs)
                {
                    _plc.RequestManager.BatchReadRequests.ForEach(r => r.UpdateValues());
                    _plc.RequestManager.RandomReadRequests.ForEach(r => r.UpdateValues());
                }

                //TCP Disconnection
            }
        }
     
        public PLC AppendSlavePLC(string name, int logicalNumber, int networkNumber, int pcNumber)
        {
            var _newPLC = PLC.CreateSlave(this, name, logicalNumber, networkNumber, pcNumber);
            if (this.DictionaryOfPLCs.TryAdd(_newPLC.LogicalNumber.ToString(), _newPLC)) this.PLCs.Add(_newPLC);
            return _newPLC;
        }

        public RequestSetting? AppendRequestSetting(string device, string address, int size, eDataType dataType = eDataType.None)
        {
            var _newRequestSetting = RequestSetting.Create(this, device, address, size, dataType);
            if (this.RequestManager.DictionaryOfRequestSettings.TryAdd(device + address, _newRequestSetting))
            {
                this.RequestManager.RequestSettings.Add(_newRequestSetting);
                return _newRequestSetting;
            }
            return null;
        }
        

        public static PLC CreateMaster(string name, int logicalNumber, string ipAddress, int port) 
        {
            return new PLC()
            {
                Mode = eMode.Master,
                Name = name,
                LogicalNumber = logicalNumber,
                IPAddress = ipAddress,
                Port = port,
            };
        }

        public static PLC CreateSlave(PLC masterPLC, string name, int logicalNumber, int networkNumber, int pcNumber)
        {
            return new PLC()
            {
                Mode = eMode.Slave,
                Name = name,
                LogicalNumber = logicalNumber,
                MasterPLC = masterPLC,
                NetworkNumber = networkNumber,
                PcNumber = pcNumber,
            };
        } 


        

       

    }
}
