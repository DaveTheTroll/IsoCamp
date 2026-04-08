using System.ComponentModel;
using System.Text.Json.Serialization;

namespace IsoCamp
{

    public class Camp
    {
        [JsonPropertyName("event")]
        public Event? Events { get; set; }
        [JsonPropertyName("layers")]
        public List<Layer>? Layers { get; set; }
        [JsonPropertyName("groups")]
        public List<Group>? Groups { get; set; }
        [JsonPropertyName("tents")]
        public List<Tent>? Tents { get; set; }

        public IEnumerable<Tent>? TentsByLayer(int eventId, int layerId)
            => Tents?.Where(tent => tent.LayerId == layerId && tent.EventId == eventId);
        
    }
    public class Base
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Event : Base
    {
        [JsonPropertyName("year")]
        public int Year { get; set; }
        [JsonPropertyName("event_number")]
        public int EventNumber { get; set; }
        [JsonPropertyName("locked"), JsonConverter(typeof(CampBool01Converter))]
        public bool Locked { get; set; }
        [JsonPropertyName("created_at"), JsonConverter(typeof(CampDateTimeConverter))]
        public DateTime CreatedAt { get; set; }
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Layer : Base
    {
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Group : Base
    {
        [JsonPropertyName("layer_id")]
        public int LayerId { get; set; }

        [JsonPropertyName("colour"), JsonConverter(typeof(CampColorConverter))]
        public Color Color { get; set; }
        [JsonPropertyName("short_code")]
        public string? ShortCode { get; set; }

        public override string ToString() => ShortCode ?? "";
    }

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Tent
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("event_id")]
        public int EventId { get; set; }
        [JsonPropertyName("layer_id")]
        public int LayerId { get; set; }
        [JsonPropertyName("camping_group_id")]
        public int? GroupId { get; set; }
        [JsonPropertyName("lat")]
        public float Latitude { get; set; }
        [JsonPropertyName("lng")]
        public float Longitude { get; set; }
        [JsonPropertyName("rotation")]
        public float Rotation { get; set; }
        [JsonPropertyName("width")]
        public float Width { get; set; }
        [JsonPropertyName("depth")]
        public float Depth { get; set; }
        public enum _Shape
        {
            capsule, circular, rectangular
        }
        [JsonPropertyName("shape"), JsonConverter(typeof(CampEnumConverter<_Shape>))]
        public _Shape Shape { get; set; }
        [JsonPropertyName("guy_rope_zone")]
        public float? GuyRopeZone { get; set; }
        public enum _Style
        {
            tent, awning, area
        }
        [JsonPropertyName("style"), JsonConverter(typeof(CampEnumConverter<_Style>))]
        public _Style Style { get; set; }
        [JsonPropertyName("tent_code")]
        public string? TentCode { get; set; }
        [JsonPropertyName("has_awning"), JsonConverter(typeof(CampBool01Converter))]
        public bool HasAwning { get; set; }
        [JsonPropertyName("awning_width")]
        public float AwningWidth { get; set; }
        [JsonPropertyName("awning_depth")]
        public float AwningDepth { get; set; }

        public string GetFullCode(Camp camp)
        {
            Group? group = camp.Groups.FirstOrDefault(group => group.Id == GroupId);
            return $"{group}{TentCode}";
        }
    }
}
