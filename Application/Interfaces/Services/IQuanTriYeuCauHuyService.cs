using System.Collections.Generic;
using Application.DTOs.Admin;

namespace Application.Interfaces.Services
{
    public interface IQuanTriYeuCauHuyService
    {
        List<YeuCauHuyAdminDto> LayDanhSachChoDuyet();

        string Duyet(int maYeuCau);

        string TuChoi(int maYeuCau);
    }
}
