using Amazon;
using Amazon.Runtime;
using Amazon.SecurityToken;
using Amazon.SecurityToken.Model;
using Asa.Amazon.FbaDemo.Amazon;
using Asa.Amazon.FbaDemo.Amazon.Model;

namespace Asa.Amazon.FbaDemo;

class Program
{
    private static async Task Main(string[] _)
    {
        var serviceUrl = "https://artio-beta-pdx.xbsc.intech.amazon.dev";
        var region = RegionEndpoint.USWest2;
        var sourceAccessKey = "<sourceAccessKey>";
        var sourceSecretKey = "<sourceSecretKey>";
        var roleArnToAssume = "arn:aws:iam::<accountId>:role/CarrierPublishTrackingIdMappingRole";
        var baseCredentials = new BasicAWSCredentials(sourceAccessKey, sourceSecretKey);
        var client = new AmazonSecurityTokenServiceClient(baseCredentials, region);
        var assumeRoleReq = new AssumeRoleRequest
        {
            DurationSeconds = 1600,
            RoleSessionName = "test-session-1",
            RoleArn = roleArnToAssume
        };

        try
        {
            var assumeRoleRes = await client.AssumeRoleAsync(assumeRoleReq);

            var client3 = new AmazonFbaClient(assumeRoleRes.Credentials, serviceUrl, region);

            await client3.PublishTrackingIdAsync(new PublishTrackingIdRequest
            {
                FbaShipmentId = "FBA123456789",
                CarrierScac = "ABCD",
                TrackingId = "AEBCE1223",
                TransportMode = TransportMode.Ocean,
                Timestamp = DateTime.Now.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffK")
            });
        }
        catch (Exception e)
        {
            Console.WriteLine("ERR:" + e.Message);
            return;
        }

        Console.WriteLine("SUCCESS");
    }
}
