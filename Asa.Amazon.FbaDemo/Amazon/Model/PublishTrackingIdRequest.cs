using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Amazon.Runtime;

namespace Asa.Amazon.FbaDemo.Amazon.Model;

public class PublishTrackingIdRequest : AmazonWebServiceRequest
{
    /// <summary>
    /// Amazon FBA shipment id.
    /// 格式应匹配 ^FBA[a-zA-Z0-9]{9}$。
    /// </summary>
    [Required(ErrorMessage = "FBA Shipment ID 是必需的。")]
    [RegularExpression("^FBA[a-zA-Z0-9]{9}$", ErrorMessage = "FBA Shipment ID 格式不正确。")]
    [JsonPropertyName("fbaShipmentId")]
    public string FbaShipmentId { get; set; } = null!;

    /// <summary>
    /// SCAC code issued by NMFTA, 它是一个唯一的 2 到 6 位字母数字代码。
    /// 格式应匹配 ^[a-zA-Z0-9]{2,6}$。
    /// </summary>
    [Required(ErrorMessage = "Carrier SCAC 是必需的。")]
    [RegularExpression("^[a-zA-Z0-9]{2,6}$", ErrorMessage = "Carrier SCAC 格式不正确。")]
    [JsonPropertyName("carrierScac")]
    public string CarrierScac { get; set; } = null!;

    /// <summary>
    /// Carrier提供的用于特定货件端到端事件跟踪的跟踪ID。
    /// </summary>
    [Required(ErrorMessage = "Tracking ID 是必需的。")]
    [JsonPropertyName("trackingId")]
    public string TrackingId { get; set; } = null!;

    /// <summary>
    /// 运输模式。引用了外部的 TransportMode Schema。
    /// 假设 TransportMode 是一个枚举或另一个类。
    /// </summary>
    [Required(ErrorMessage = "Transport Mode 是必需的。")]
    [JsonPropertyName("transportMode")]
    // 假设 TransportMode 是一个枚举或类
    public TransportMode TransportMode { get; set; }

    /// <summary>
    /// 起运国代码，2个大写字母的代码。
    /// 格式应匹配 ^[A-Z]{2}$。
    /// </summary>
    [Required(ErrorMessage = "Ship From Country Code 是必需的。")]
    [RegularExpression("^[A-Z]{2}$", ErrorMessage = "Ship From Country Code 格式不正确。")]
    [JsonPropertyName("shipFromCountryCode")]
    public string ShipFromCountryCode { get; set; } = null!;

    /// <summary>
    /// 数据变更的时间戳，用于防止旧数据更新。
    /// 格式为 date-time。
    /// </summary>
    [Required(ErrorMessage = "Timestamp 是必需的。")]
    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = null!;

    /// <summary>
    /// 提单号 (BOL)。
    /// </summary>
    [JsonPropertyName("billOfLading")]
    public string? BillOfLading { get; set; }

    /// <summary>
    /// 箱子数量。
    /// </summary>
    [JsonPropertyName("numBoxes")]
    public decimal? NumBoxes { get; set; } // 使用 decimal? 以匹配 type: number 且非 required 的情况
}