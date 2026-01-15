using Library.DAL;
using Library.ENTITY;
using System.Collections.Generic;

namespace Library.BLL
{
    public class RaporManager
    {
        RaporDAL _dal = new RaporDAL();

        public List<RaporEnCokOkunan> EnCokOkunanlariListele()
        {
            return _dal.GetEnCokOkunanlar();
        }

        public List<RaporKategori> KategoriBazliListele()
        {
            return _dal.GetKategoriBazli();
        }

        public List<RaporUyeDurum> UyeAktiflikListele()
        {
            return _dal.GetUyeAktiflik();
        }
        public List<RaporGeciken> GecikenleriListele()
        {
            return _dal.GetGecikenler();
        }
    }
}