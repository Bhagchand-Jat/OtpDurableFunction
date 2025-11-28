using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;
using System.Text.Json;
using System.Xml;

namespace OtpDurableFunction.Utilities
    {
    public static class JsonConverter
        {

        //public static bool IsXmlRequest(HttpRequestData req)
        //    {
        //    if (req.Headers.TryGetValues("Content-Type", out var ct))
        //        {
        //        return ct.Any(h => h.Contains("xml", StringComparison.OrdinalIgnoreCase));
        //        }
        //    return false;
        //    }

        //public static string ConvertXmlToJsonArray(string xmlText)
        //    {
        //    if (string.IsNullOrWhiteSpace(xmlText))
        //        throw new ArgumentException("XML text is empty.", nameof(xmlText));

        //    var items = StreamXmlItems(xmlText).ToList();

        //    if (items.Count == 0)
        //        throw new Exception("XML does not contain <Item> records.");

        //    return JsonConvert.SerializeObject(items, Newtonsoft.Json.Formatting.None);
        //    }

        //public static IEnumerable<Dictionary<string, object?>> StreamXmlItems(string xml)
        //    {
        //    using var reader = XmlReader.Create(new StringReader(xml),
        //        new XmlReaderSettings { IgnoreWhitespace = true });

        //    Dictionary<string, object?>? current = null;
        //    string? currentProperty = null;

        //    while (reader.Read())
        //        {
        //        if (reader.NodeType == XmlNodeType.Element)
        //            {
        //            if (reader.Name == "Item")
        //                {
        //                current = [];
        //                }
        //            else if (current != null)
        //                {
        //                currentProperty = reader.Name;

        //                if (reader.IsEmptyElement)
        //                    {
        //                    current[currentProperty] = "";
        //                    }
        //                }
        //            }
        //        else if (reader.NodeType == XmlNodeType.Text && current != null && currentProperty != null)
        //            {
        //            current[currentProperty] = reader.Value.Trim();
        //            }
        //        else if (reader.NodeType == XmlNodeType.EndElement && current != null)
        //            {
        //            if (reader.Name == "Item")
        //                {
        //                yield return current;
        //                current = null;
        //                }
        //            else if (currentProperty == reader.Name)
        //                {
        //                if (!current.ContainsKey(currentProperty))
        //                    current[currentProperty] = "";
        //                }
        //            }
        //        }
        //    }

        public static List<Dictionary<string, object?>> ParseStreaming(string jsonPayload)
            {
            var bytes = Encoding.UTF8.GetBytes(jsonPayload);
            var reader = new Utf8JsonReader(bytes);

            var results = new List<Dictionary<string, object?>>();
            Dictionary<string, object?>? current = null;
            string? currentProp = null;

            while (reader.Read())
                {
                switch (reader.TokenType)
                    {
                    case JsonTokenType.StartObject:
                        current = [];
                        break;

                    case JsonTokenType.PropertyName:
                        currentProp = reader.GetString();
                        break;

                    case JsonTokenType.String:
                        current![currentProp!] = reader.GetString();
                        break;

                    case JsonTokenType.Number:
                        current![currentProp!] = reader.TryGetInt64(out var l) ? l : reader.GetDouble();
                        break;

                    case JsonTokenType.True:
                        if (current != null && currentProp != null) current[currentProp] = true;
                        break;

                    case JsonTokenType.False:
                        if (current != null && currentProp != null) current[currentProp] = false;
                        break;

                    case JsonTokenType.Null:
                        current![currentProp!] = null;
                        break;

                    case JsonTokenType.EndObject:
                        results.Add(current!);
                        break;

                    default:
                        break;

                    }
                }

            return results;
            }
        }
    }
