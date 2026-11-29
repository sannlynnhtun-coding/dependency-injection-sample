namespace DependencyInjectionSample.Services;

public class FakeOtpService : IOtpService
{
    private readonly Dictionary<string, DateTime> _otpStore = new Dictionary<string, DateTime>();
    private readonly TimeSpan _otpValidityDuration = TimeSpan.FromMinutes(5);

    public string GenerateOtp()
    {
        var otp = new Random().Next(100000, 999999).ToString();
        _otpStore[otp] = DateTime.UtcNow;
        return otp;
    }

    public bool ValidateOtp(OtpRequest request)
    {
        if (_otpStore.TryGetValue(request.Otp, out var generatedTime))
        {
            if (DateTime.UtcNow - generatedTime <= _otpValidityDuration)
            {
                _otpStore.Remove(request.Otp); // Remove OTP after successful validation
                return true;
            }
            else
            {
                _otpStore.Remove(request.Otp); // Remove expired OTP
            }
        }
        return false;
    }
}

public class SmsPoshOtpService : IOtpService
{
    private readonly Dictionary<string, DateTime> _otpStore = new Dictionary<string, DateTime>();
    private readonly TimeSpan _otpValidityDuration = TimeSpan.FromMinutes(5);
    public string GenerateOtp()
    {
        var otp = new Random().Next(100000, 999999).ToString();
        _otpStore[otp] = DateTime.UtcNow;
        return otp;
    }
    public bool ValidateOtp(OtpRequest request)
    {
        if (_otpStore.TryGetValue(request.Otp, out var generatedTime))
        {
            if (DateTime.UtcNow - generatedTime <= _otpValidityDuration)
            {
                _otpStore.Remove(request.Otp); // Remove OTP after successful validation
                return true;
            }
            else
            {
                _otpStore.Remove(request.Otp); // Remove expired OTP
            }
        }
        return false;
    }
}

public class TwilloOtpService : IOtpService
{
    private readonly Dictionary<string, DateTime> _otpStore = new Dictionary<string, DateTime>();
    private readonly TimeSpan _otpValidityDuration = TimeSpan.FromMinutes(5);
    public string GenerateOtp()
    {
        var otp = new Random().Next(100000, 999999).ToString();
        _otpStore[otp] = DateTime.UtcNow;
        return otp;
    }
    public bool ValidateOtp(OtpRequest request)
    {
        if (_otpStore.TryGetValue(request.Otp, out var generatedTime))
        {
            if (DateTime.UtcNow - generatedTime <= _otpValidityDuration)
            {
                _otpStore.Remove(request.Otp); // Remove OTP after successful validation
                return true;
            }
            else
            {
                _otpStore.Remove(request.Otp); // Remove expired OTP
            }
        }
        return false;
    }
}

public class OtpRequest
{
    public string Otp { get; set; }
}

public class OtpResponse
{
    public bool IsValid { get; set; }
    public string Message { get; set; }
}

public interface IOtpService
{
    string GenerateOtp();
    bool ValidateOtp(OtpRequest request);
}
