using Library.DAL;
using Library.ENTITY;
using System;

namespace Library.BLL
{
    public class YazarManager
    {
        YazarVeriDal _dal = new YazarVeriDal();

        public Yazar RastgeleYazarGetir()
        {
            return _dal.RastgeleYazarGetir();
        }
    }
}