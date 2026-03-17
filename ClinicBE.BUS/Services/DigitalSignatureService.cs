using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using ClinicBE.Core.Constants;

namespace ClinicBE.BUS.Services
{
    public class DigitalSignatureService
    {
        public X509Certificate2 GetOrCreateCertificate()
        {
            if (File.Exists(DigitalSignatureConstants.CertificatePath))
            {
                return new X509Certificate2(DigitalSignatureConstants.CertificatePath, DigitalSignatureConstants.CertificatePassword);
            }
            else
            {
                var cert = GenerateSelfSignedCertificate();
                File.WriteAllBytes(DigitalSignatureConstants.CertificatePath, cert.Export(X509ContentType.Pfx, DigitalSignatureConstants.CertificatePassword));
                return cert;
            }
        }

        private X509Certificate2 GenerateSelfSignedCertificate()
        {
            using (var rsa = RSA.Create(2048))
            {
                var req = new CertificateRequest(
                    $"CN={DigitalSignatureConstants.Issuer}",
                    rsa,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);

                var cert = req.CreateSelfSigned(
                    DateTimeOffset.Now,
                    DateTimeOffset.Now.AddYears(DigitalSignatureConstants.ValidityYears));
                return cert;
            }
        }

        public byte[] SignData(byte[] data)
        {
            var cert = GetOrCreateCertificate();
            using (var rsa = cert.GetRSAPrivateKey())
            {
                return rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }

        public bool VerifySignature(byte[] data, byte[] signature)
        {
            var cert = GetOrCreateCertificate();
            using (var rsa = cert.GetRSAPublicKey())
            {
                return rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
        }
    }
}

