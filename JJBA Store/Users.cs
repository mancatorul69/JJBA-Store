using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JJBA_Store
{
    public class Users
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public bool isAdmin { get; set; }

    }
}