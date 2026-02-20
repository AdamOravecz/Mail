using Sendmail.Models.DTOs;

namespace Sendmail.Services.IMail
{
    public interface ISend
    {
        void Send(SendMailDto sendMailDto);
    }
}
