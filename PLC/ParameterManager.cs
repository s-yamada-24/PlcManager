using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Main.Model.PLC
{
    public class ParameterManager
    {
        public Dictionary<string, Parameter> DictionaryOfParameters { get; set; } = new Dictionary<string, Parameter>();

        public void AppendParameters(RequestManager requestManager)
        {
            foreach (var _device in requestManager.DictionaryOfDevices.Values)
            {
                foreach (var _group in _device.RequestGroups)
                {
                    foreach (var _parameter in _group.Parameters.Values)
                    {
                        this.DictionaryOfParameters.TryAdd(_parameter.Key, _parameter);
                    }
                }
            }
        }

        public Parameter? GetParameter(int logicalNumber, string deviceAddress)
        {
            if (this.DictionaryOfParameters.TryGetValue(logicalNumber.ToString() + "-" + deviceAddress, out var _parameter)) return _parameter;
            return null;
        }

        public class Parameter
        {
            public int LogicalNumber { get; set; } = 0;
            public string Device { get; set; } = "";
            public int Address { get; set; } = 0;
            public byte[] Words { get; set; } = new byte[2];
            public DateTime UpdatedAt { get; set; } = DateTime.Now;
            public Parameter? NextParameter { get; set; }


            public string Key => this.LogicalNumber + "-" + this.Device + this.Address.ToString();
            public short ToShort => BitConverter.ToInt16(this.Words, 0);
            public string ToText => string.Concat((char)this.Words[1], (char)this.Words[0]);

            public static Parameter Create(int logicalNumber, string device, int address, Parameter nextParameter = null)
            {
                return new Parameter()
                {
                    LogicalNumber = logicalNumber,
                    Device = device,
                    Address = address,
                    NextParameter = nextParameter,
                };
            }

            public void Update(byte lowerByte, byte upperByte)
            {
                this.Words[0] = lowerByte;
                this.Words[1] = upperByte;
                this.UpdatedAt = DateTime.Now;
            }

            public byte[] GetWords(int size = 1, bool swap = true)
            {
                size = Math.Max(size, 1);
                var _words = new byte[size];
                var _currentParameter = this;

                if (swap)
                {
                    for (int i = 0; i < size; i++)
                    {
                        if (_currentParameter != null)
                        {
                            if (i % 2 == 0)
                            {
                                _words[i] = _currentParameter.Words[1];
                            }
                            else
                            {
                                _words[i] = _currentParameter.Words[0];
                                _currentParameter = _currentParameter.NextParameter;
                            }
                        }
                        else
                        {
                            _words[i] = 0;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < size; i++)
                    {
                        if (_currentParameter != null)
                        {
                            if (i % 2 == 0)
                            {
                                _words[i] = _currentParameter.Words[0];
                            }
                            else
                            {
                                _words[i] = _currentParameter.Words[1];
                                _currentParameter = _currentParameter.NextParameter;
                            }
                        }
                        else
                        {
                            _words[i] = 0;
                        }
                    }
                }



                return _words;
            }

            //public string GetText(int size = 1)
            //{
            //    size = Math.Max(size, 1);
            //    var _text = new StringBuilder();
            //    var _currentParameter = this;

            //    for (int i = 0; i < size; i++)
            //    {
            //        if (_currentParameter != null) _text.Append(_currentParameter.ToText);
            //    }

            //    return _text.ToString();
            //}

            public short GetShort() => BitConverter.ToInt16(this.GetWords(2, true), 0);
            public int GetInteger() => BitConverter.ToInt32(this.GetWords(4, true), 0);
            public float GetSingle() => BitConverter.ToSingle(this.GetWords(2, true));
            public double GetDouble() => BitConverter.ToDouble(this.GetWords(8, true), 0);
            public string GetString(int size) => Encoding.ASCII.GetString(this.GetWords(size, true));

        }
    }
}
