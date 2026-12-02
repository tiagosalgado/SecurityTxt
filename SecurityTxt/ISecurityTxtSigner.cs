namespace SecurityTxt;

/// <summary>
/// Signs the security.txt content, as recommended by RFC 9116 section 3.3.
/// Register an implementation in the service collection to serve a signed file.
/// </summary>
/// <remarks>
/// The implementation must return an OpenPGP cleartext signature (RFC 4880 section 7) of the content,
/// for example produced with BouncyCastle or by invoking <c>gpg --clearsign</c>.
/// It is called once, when the endpoint is first set up.
/// When signing, also set <see cref="SecurityTxtOptions.Canonical"/>.
/// </remarks>
public interface ISecurityTxtSigner
{
    /// <summary>Returns the signed document for <paramref name="content"/>.</summary>
    string Sign(string content);
}
