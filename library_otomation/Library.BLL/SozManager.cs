using Library.DAL;
using Library.ENTITY;

namespace Library.BLL
{
    public class SozManager
    {
        SozDAL _sozDAL = new SozDAL();

        public Soz GununSozunuGetir()
        {
            return _sozDAL.RastgeleSozGetir();
        }
    }
}