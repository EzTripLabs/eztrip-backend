using System.Security.Cryptography;
using MimeKit;
using MimeKit.Cryptography;

namespace Trips.Infrastructure.Email;

public static class DkimSigningExtensions
{
    public static void SignWithDkim(this MimeMessage message, string privateKeyPath, string domain, string selector)
    {
        if (!File.Exists(privateKeyPath))
            return;

        var rsa = RSA.Create();

        try
        {
            var pem = File.ReadAllText(privateKeyPath);
            rsa.ImportFromPem(pem);

            var headerList = new HeaderId[]
            {
                HeaderId.From,
                HeaderId.To,
                HeaderId.Subject,
                HeaderId.MessageId,
                HeaderId.Date,
                HeaderId.MimeVersion,
                HeaderId.ContentType
            };

            var signer = new DkimSigner(
				rsa.AsAsymmetricKeyParameter(),
				domain,
				selector,
				DkimSignatureAlgorithm.RsaSha256
			)
            {
                HeaderCanonicalizationAlgorithm = DkimCanonicalizationAlgorithm.Relaxed,
                BodyCanonicalizationAlgorithm = DkimCanonicalizationAlgorithm.Relaxed,
                AgentOrUserIdentifier = $"@{domain}"
            };

            message.Prepare(EncodingConstraint.SevenBit);

			signer.Sign(message, headerList);
        }
        finally
        {
            rsa.Dispose();
        }
    }
}
