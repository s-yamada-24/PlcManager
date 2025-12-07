using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ConsoleApp1.Main.Model.PLC.PLC;
using System.Xml.Serialization;
using static ConsoleApp1.Main.Model.PLC.RequestManager;
using static ConsoleApp1.Main.Model.PLC.ParameterManager;
using System.Runtime.CompilerServices;

namespace ConsoleApp1.Main.Model.PLC
{
    public class RequestManager
    {
        [XmlIgnore]
        public PLC? PLC { get; set; }
        public List<RequestSetting> RequestSettings { get; set; } = new List<RequestSetting>();
        [XmlIgnore]
        public Dictionary<string, RequestSetting> DictionaryOfRequestSettings { get; set; } = new Dictionary<string, RequestSetting>();

        [XmlIgnore]
        public Dictionary<string, Device> DictionaryOfDevices { get; set; } = new Dictionary<string, Device>();
        [XmlIgnore]
        public List<BatchReadRequest> BatchReadRequests { get; set; } = new List<BatchReadRequest>();
        [XmlIgnore]
        public List<RandomReadRequest> RandomReadRequests { get; set; } = new List<RandomReadRequest>();


        public enum eDataType
        {
            None,
            Bit,
            Byte,
            Short,
            Integer,
            Single,
            Double,
            String
        }

        public static int ToInt(string number)
        {
            if (int.TryParse(number, out var _val1)) return _val1;
            return -1;
        }
        public static int ToIntFromHexadecimal(string number)
        {
            if (int.TryParse(number, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var _val2)) return _val2;
            return -1;
        }

        public void Initialize(PLC plc)
        {
            this.PLC = plc;
            this.DictionaryOfRequestSettings.Clear();
            foreach (var _setting in this.RequestSettings)
            {
                _setting.PLC = this.PLC;
                this.DictionaryOfRequestSettings.TryAdd(_setting.Device + _setting.Address, _setting);
            }

            this.DictionaryOfDevices.Clear();
            foreach (var _setting in this.RequestSettings)
            {
                if (this.DictionaryOfDevices.TryGetValue(_setting.Device, out var _device))
                {
                    _device.RequestSettings.Add(_setting);
                }
                else
                {
                    var _newDevice = new Device() { Name = _setting.Device, LogicalNumber = this.PLC.LogicalNumber};
                    _newDevice.RequestSettings.Add(_setting);
                    this.DictionaryOfDevices.TryAdd(_newDevice.Name, _newDevice);
                }
            }

            foreach (var _group in this.DictionaryOfDevices.Values)
            {
                _group.Grouping();
            }

            #region リクエストセットを作成する
            this.BatchReadRequests.Clear();
            this.RandomReadRequests.Clear();

            var _randomReadRequestBuffer = RandomReadRequest.Create(this.PLC.NetworkNumber, this.PLC.PcNumber);
            foreach (var _device in this.DictionaryOfDevices.Values)
            {
                foreach (var _group in _device.RequestGroups)
                {
                    if (_group.Size > 10)
                    {
                        this.BatchReadRequests.Add(BatchReadRequest.Create(this.PLC.NetworkNumber, this.PLC.PcNumber, _device.Name, _group));
                    }
                    else
                    {
                        if (_randomReadRequestBuffer.Check(_group.Size))
                        {
                            _randomReadRequestBuffer.Add(_device.Name, _group);
                        }
                        else
                        {
                            this.RandomReadRequests.Add(_randomReadRequestBuffer);
                            _randomReadRequestBuffer = RandomReadRequest.Create(this.PLC.NetworkNumber, this.PLC.PcNumber);
                            _randomReadRequestBuffer.Add(_device.Name, _group);
                        }
                    }
                }
            }
            if (_randomReadRequestBuffer.Parameters.Count > 0)
            {
                this.RandomReadRequests.Add(_randomReadRequestBuffer);
            }
            #endregion
        }

        public class BatchReadRequest
        {
            public int NetworkNumber { get; set; } = 0;
            public int PcNumber { get; set; } = 0;
            public string Device { get; set; } = "";
            public int Address { get; set; } = 0;
            public int Size { get; set; } = 0;
            public Device.RequestGroup Group { get; set; }

            public void UpdateValues()
            {
                #region McpXのインスタンスを引数として、McpX.BatchReadコマンドを実行する。結果をGroupのParameterへ更新する。

                #endregion
            }

            public static BatchReadRequest Create(int networkNumber, int pcNumber, string device, Device.RequestGroup group)
            {
                return new BatchReadRequest()
                {
                    NetworkNumber = networkNumber,
                    PcNumber = pcNumber,
                    Device = device,
                    Address = group.StartAddress,
                    Size = group.Size,
                    Group = group,
                };
            }


        }

        public class RandomReadRequest
        {
            public static int Maximum { get; set; } = 150;
            public int NetworkNumber { get; set; } = 0;
            public int PcNumber { get; set; } = 0;
            public List<Parameter> Parameters { get; set; } = new List<Parameter>();

            public bool Check(int size)
            {
                return this.Parameters.Count + size <= Maximum;
            }

            public void Add(string device, Device.RequestGroup group)
            {
                foreach (var parameter in group.Parameters.Values)
                {
                    this.Parameters.Add(parameter);
                }
            }

            public void UpdateValues()
            {
                #region McpXのインスタンスを引数として、McpX.RandomReadコマンドを実行する。結果をGroupのParameterへ更新する。

                #endregion
            }

            public static RandomReadRequest Create(int networkNumber, int pcNumber)
            {
                return new RandomReadRequest()
                {
                    NetworkNumber = networkNumber,
                    PcNumber = pcNumber,
                };
            }
        }


        public class RequestSetting
        {
            [XmlIgnore]
            public PLC? PLC { get; set; } 
            public int LogicalNumber { get; set; } = 0;
            public string Device { get; set; } = "";
            public string Address { get; set; } = "";
            public int Size { get; set; } = 1;
            public eDataType DataType { get; set; } = eDataType.None;

            public int StartAddress { get; set; } = 0;
            public int EndAddress { get; set; } = 0;

            public string GetValue()
            {
                var _parameter = this.PLC.PLCManager.ParameterManager.GetParameter(this.LogicalNumber, this.Device + this.StartAddress.ToString());
                switch (this.DataType)
                {
                    case eDataType.None: return "";
                    case eDataType.Bit: return _parameter.GetShort().ToString();
                    case eDataType.Byte: return _parameter.GetShort().ToString();
                    case eDataType.Short: return _parameter.GetShort().ToString();
                    case eDataType.Integer: return _parameter.GetInteger().ToString();
                    case eDataType.Single: return _parameter.GetSingle().ToString();
                    case eDataType.Double: return _parameter.GetDouble().ToString();
                    case eDataType.String: return _parameter.GetString(this.Size * 2).Trim();
                    default: return "";
                }
            }

            public static RequestSetting Create(PLC plc, string device, string address, int size, eDataType dataType = eDataType.None)
            {
                var _startAddress = (device == "Y" || device == "M") ? ToIntFromHexadecimal(address) : ToInt(address);
                return new RequestSetting()
                {
                    PLC = plc,
                    LogicalNumber = plc.LogicalNumber,
                    Device = device,
                    Address = address,
                    Size = size,
                    DataType = dataType,
                    StartAddress = _startAddress,
                    EndAddress = _startAddress + size - 1,
                };
            }
        }

        public class Device()
        {
            public static int Margin { get; set; } = 50;
            public static int MaxLength { get; set; } = 800;

            public int LogicalNumber { get; set; } = 0;
            public string Name { get; set; } = "";
            public List<RequestGroup> RequestGroups { get; set; } = new List<RequestGroup>();
            public List<RequestSetting> RequestSettings { get; set; } = new List<RequestSetting>();

            public class RequestGroup
            {
                public int StartAddress { get; set; } = 0;
                public int EndAddress { get; set; } = 0;
                public int Size => this.Addresses.Count;
                public List<int> Addresses { get; set; } = new List<int>();
                public Dictionary<int, Parameter> Parameters { get; set; } = new Dictionary<int, Parameter>();


                public RequestGroup() { }

                public void CreateAddressesAndParameters(int logicalNumber, string device)
                {
                    this.Addresses.Clear();
                    for (int i = this.StartAddress; i <= this.EndAddress; i++)
                    {
                        this.Addresses.Add(i);
                    }

                    this.Parameters.Clear();
                    Parameter? _currentParameter = null;
                    for (int i = this.Addresses.Count - 1; i >= 0; i--)
                    {
                        var _newParameter = Parameter.Create(logicalNumber, device, this.Addresses[i], _currentParameter);
                        this.Parameters.TryAdd(_newParameter.Address, _newParameter);
                        _currentParameter = _newParameter;
                    }
                }


            }

            public void Grouping()
            {
                this.RequestGroups.Clear();
                if (this.RequestSettings.Count == 0) return;

                // 1. ソート
                this.RequestSettings.Sort((a, b) => a.StartAddress.CompareTo(b.StartAddress));
                this.RequestGroups.Capacity = this.RequestSettings.Count;

                // --- 初期化処理 ---
                var firstItem = this.RequestSettings[0];
                int currentGroupStart = firstItem.StartAddress;
                int currentGroupEnd = firstItem.StartAddress + firstItem.Size - 1;

                // ★追加修正1: 最初のアイテムがいきなり上限を超えている場合の分割処理
                while (currentGroupEnd - currentGroupStart > MaxLength - 1)
                {
                    currentGroupStart += this.AddGroupMaximum(currentGroupStart);
                }

                // --- ループ処理 ---
                for (int i = 1; i < this.RequestSettings.Count; i++)
                {
                    var nextItem = this.RequestSettings[i];
                    int nextItemEnd = nextItem.StartAddress + nextItem.Size - 1;

                    // マージした場合の終了位置候補
                    int potentialNewEnd = (nextItemEnd > currentGroupEnd) ? nextItemEnd : currentGroupEnd;

                    // 判定: マージン内 かつ サイズ上限内
                    if (nextItem.StartAddress <= currentGroupEnd + Margin &&
                        (potentialNewEnd - currentGroupStart) <= MaxLength - 1)
                    {
                        // マージ成功
                        currentGroupEnd = potentialNewEnd;
                    }
                    else
                    {
                        // マージ不可 -> ここまでのグループを確定
                        this.AddGroup(currentGroupStart, currentGroupEnd);

                        // 新しいグループの基準をセット
                        currentGroupStart = nextItem.StartAddress;
                        currentGroupEnd = nextItemEnd;

                        // ★追加修正2: 新しいアイテム自体が上限を超えている場合の分割処理
                        // (残りが上限以下になるまで切り出して登録し続ける)
                        while (currentGroupEnd - currentGroupStart > MaxLength - 1)
                        {
                            currentGroupStart += this.AddGroupMaximum(currentGroupStart);
                        }
                    }
                }

                // 最後のグループ（または分割後の残り）を追加
                this.AddGroup(currentGroupStart, currentGroupEnd);

                // グループ毎にアドレスリストを作成する
                this.RequestGroups.ForEach(r => r.CreateAddressesAndParameters(this.LogicalNumber, this.Name));

            }

            private int AddGroupMaximum(int start)
            {
                this.RequestGroups.Add(new RequestGroup
                {
                    StartAddress = start,
                    EndAddress = start + MaxLength - 1
                });
                return MaxLength;
            }
            private void AddGroup(int start, int end)
            {
                this.RequestGroups.Add(new RequestGroup
                {
                    StartAddress = start,
                    EndAddress = end,
                });
            }
        }
    }
}
