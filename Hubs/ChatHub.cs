using Microsoft.AspNetCore.SignalR;

namespace Proje_455.Hubs
{
    public class ChatHub : Hub
    {
        public async Task MesajGonder(string gonderenId, string aliciId, string icerik)
        {
            string grupAdi = GrupIsmi(gonderenId, aliciId);
            await Clients.Group(grupAdi).SendAsync("YeniMesaj", gonderenId, icerik);
        }

        public async Task GrubaKatil(string gonderenId, string aliciId)
        {
            string grupAdi = GrupIsmi(gonderenId, aliciId);
            await Groups.AddToGroupAsync(Context.ConnectionId, grupAdi);
        }

        private string GrupIsmi(string a, string b)
        {
            return string.Compare(a, b) < 0 ? $"{a}-{b}" : $"{b}-{a}";
        }
    }
}
