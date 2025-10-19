using System;
using System.Collections;
using System.Data;
using System.Data.OleDb;

namespace kontrolsinif
{
    public class SistemKontrol : System.Windows.Forms.Form
    {
        public static OleDbConnection conn;
        public static OleDbConnection connER;
        public static OleDbConnection connSMS;
        public static OleDbDataAdapter Adapter;

        //private string defaultConStr = "" ;
        public DataView DW;
        public static string erkale;
        //private System.Data.DataSet DS;		
        public ArrayList Liste;
        public ArrayList ListeB;
        public ArrayList Listee;
        public ArrayList ListeCC;
        public ArrayList ListeCCP;
        public ArrayList ListeK;
        public DataTable TableCombo;
        public string sq1;
        public string sq2;
        public string sq3;
        public static string KullaniciId;
        public static string KullaniciYetki;
        public static string KullaniciAdi;
        public static string KullaniciFirma;
        public static string Kullaniciss;
        public static string kasayetkii;
        public static string uzakkasayet;
        public static string ccyetki;
        public static string anaekran;
        public static string esnafdeger;
        public static string popad;
        public static string popid;
        public static string kale;
        public string Sql;

        public SistemKontrol()
        {
            //  conn = new OleDbConnection("Provider=SQLOLEDB.1;Password=1111-er;Network Library=DBMSSOCN;Persist Security Info=false;User ID=sa;Initial Catalog=ERSA;Data Source=85.105.252.102,1433;DBMSSOCN=TCP/IP.");
            // conn = new OleDbConnection("Provider=SQLOLEDB;Password=123456-er;Integrated Security=SSPI;User ID=sa;Initial Catalog=ERSA;Data Source=95.9.230.62");
            // buuuuuuuuuu  

            // conn = new OleDbConnection("Provider=SQLOLEDB;Password=990296-er;Network Library = dbmssocn;User ID=sa;Initial Catalog=ERSA;Data Source=95.9.230.62,1433");
            //  conn = new OleDbConnection("Provider=SQLOLEDB;Password=9902962215;Network Library = dbmssocn;User ID=sa;Initial Catalog=KALE;Data Source=DESKTOP-45P1L39");
            conn = new OleDbConnection("Provider=SQLOLEDB;Password=9902962215;Integrated Security=SSPI;User ID=sa;Initial Catalog=KALE;Data Source=DESKTOP-45P1L39");

            //  conn = new OleDbConnection("Provider=SQLOLEDB;Password=990296-er;Network Library = dbmssocn;User ID=sa;Initial Catalog=ERSA;Data Source=192.168.1.55,1433");

            //conn = new OleDbConnection("Provider=SQLOLEDB;Password=990296-er;Network Library = dbmssocn;User ID=sa;Initial Catalog=ERSA;Data Source=176.240.48.175,1433");
            // conn = new OleDbConnection("Provider=SQLOLEDB;Password=alp;Network Library = dbmssocn;User ID=sa;Initial Catalog=ERSA;Data Source=88.247.94.175,1433");

            //connER = new OleDbConnection("Provider=SQLOLEDB;Password=Adg1907;Network Library = dbmssocn;User ID=sa;Initial Catalog=ERGUN2014;Data Source=192.168.1.57,1433");


            //  Data Source = 190.190.200.100,1433; Network Library = dbmssocn; Initial Catalog = veritabanım; User ID = myusername; password =; 
            // conn = new OleDbConnection("Provider=SQLOLEDB;Integrated Security=SSPI;Initial Catalog=ERSA;Data Source=local");
            //****ergun      conn = new OleDbConnection("Provider=SQLOLEDB;Password=2102;Network Library = dbmssocn;User ID=kale;Initial Catalog=ersa;Data Source=95.173.236.92,1433");


            //  Data Source=190.190.200.100,1433;Network Library=DBMSSOCN;Initial Catalog=DataBase_İsmi;User ID=Kullanıcı_İsmi;Password=Şifre;
            //DBMSSOCN=TCP/IP. 
            //78.186.44.70/ 85.105.252.102
            //ssssssssssssssssconn = new OleDbConnection("Provider=SQLOLEDB.1;Password=1111;Persist Security Info=false;User ID=sa;Initial Catalog=ERSA;Data Source=192.168.2.8");
            //  connSMS = new OleDbConnection("Provider=SQLOLEDB.1;Password=129902;Persist Security Info=false;User ID=smslogin;Initial Catalog=SMS;Data Source=192.168.2.45,1433");
        }
        //--------------------------------errrrrrrrrrrrr

        //--------------------------------errrrrrrrrrrrr
        public bool SistemGirisi(string Adi, string Parola)
        {
            string Sql = "SELECT * FROM KULLANICI WHERE ADI = " + "'"
                + Adi + "'" +
                " AND PAROLA = " + Parola;

            DataTable Table1 = new DataTable();
            Adapter = new OleDbDataAdapter(Sql, conn);
            Adapter.Fill(Table1);
            if (Table1.Rows.Count == 0)
                return false;
            else
                return true;
        }
        public bool pazarlamaadreFisKontrol(string Adres)
        {
            if (Adres != "")
            {
                string Sql = "SELECT * FROM PAZARLAMA WHERE ADRES = " + "'"
                + Adres + "'";
                DataTable Table1 = new DataTable();
                Adapter = new OleDbDataAdapter(Sql, conn);
                Adapter.Fill(Table1);

                if (Table1.Rows.Count == 0)
                    return false;

                else
                    return true;
            }

            else
            {
                return true;
            }
        }
        //****************************************************************
        ///



        public void kullaniciekle(string kullaniciadd, string sifree, string add, string soyadd)
        {
            OleDbCommand Komut = new OleDbCommand("KULLANICIEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KULLANICIADI", OleDbType.Char);
            Komut.Parameters.Add("@SIFRE", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);

            Komut.Parameters["@KULLANICIADI"].Value = kullaniciadd;
            Komut.Parameters["@SIFRE"].Value = sifree;
            Komut.Parameters["@AD"].Value = add;
            Komut.Parameters["@SOYAD"].Value = soyadd;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void kullaniyetkitanim(int idd, int tamyet)
        {
            OleDbCommand Komut = new OleDbCommand("KULLANICTY", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TAMYETKI", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = idd;
            Komut.Parameters["@TAMYETKI"].Value = tamyet;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public DataView kullanicigetirA()
        {
            string Sql = "SELECT * FROM KULLANICI";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;


        }
        public void kullaniciKayitSil(int id, string dd)
        {
            OleDbCommand Komut = new OleDbCommand("KULLANICISILA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DEGERAA", OleDbType.Char);
            Komut.Parameters["@ID"].Value = id;
            Komut.Parameters["@DEGERAA"].Value = dd;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }

        public void kullaniciguncelle(int IDD, int resdurum)
        {
            OleDbCommand Komut = new OleDbCommand("KULLANICITY", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TAMYETKI", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@TAMYETKI"].Value = resdurum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        //**************************************************

        public DataView erhankilcierr()
        {

            string Sql = " SELECT TBLSTHAR.STHAR_GCMIK,TBLSTHAR.FISNO, TBLSTSABIT.STOK_ADI,TBLSTSABIT.URETICI_KODU,TBLSTSABIT.STOK_KODU FROM TBLSTSABIT " +

            "INNER JOIN TBLSTHAR ON TBLSTSABIT.STOK_KODU = TBLSTHAR.STOK_KODU";


            Adapter = new OleDbDataAdapter(Sql, connER);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView IDNOgetirer()
        {
            string Sql = "SELECT IDENT_CURRENT('musteri') ID";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public bool bmusteriFisKontrol(string Seri, string FisNo, string Musteriidd)
        {
            if ((FisNo != "") & (Seri != "") & (Musteriidd != ""))
            {
                string Sql = "SELECT * FROM BMUSTERI WHERE SERI = " + "'"
                + Seri + "'" + " AND  FISNO = " + "'"
                + FisNo + "'" + " AND  MUSTERINO = " + "'"
                + Musteriidd + "'";

                DataTable Table1 = new DataTable();
                Adapter = new OleDbDataAdapter(Sql, conn);
                Adapter.Fill(Table1);

                if (Table1.Rows.Count == 0)
                    return false;

                else
                    return true;
            }

            else
            {
                return true;
            }
        }

        public bool amusteriFisKontrol(string Seri, string FisNo, string Musteriidd)
        {
            if ((FisNo != "") & (Seri != "") & (Musteriidd != ""))
            {
                string Sql = "SELECT * FROM AMUSTERI WHERE SERI = " + "'"
                + Seri + "'" + " AND  FISNO = " + "'"
                + FisNo + "'" + " AND  MUSTERINO = " + "'"
                + Musteriidd + "'";

                DataTable Table1 = new DataTable();
                Adapter = new OleDbDataAdapter(Sql, conn);
                Adapter.Fill(Table1);

                if (Table1.Rows.Count == 0)
                    return false;

                else
                    return true;
            }

            else
            {
                return true;
            }
        }

        public bool FisKontrol(string Seri, string FisNo)
        {
            if (((FisNo != "") || (FisNo != "0")) & (Seri != ""))
            {
                string Sql = "SELECT FISNO FROM musteri WHERE SERI = " + "'"
                + Seri + "'" + " AND  FISNO = " + "'"
                + FisNo + "'";

                DataTable Table1 = new DataTable();
                Adapter = new OleDbDataAdapter(Sql, conn);
                Adapter.Fill(Table1);

                if (Table1.Rows.Count == 0)
                    return false;

                else
                    return true;
            }
            else
            {
                return true;
            }
        }
        public DataView IDNOgetir()
        {
            string Sql = "SELECT IDENT_CURRENT('BARKOD') ID";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView idmusterigetir(int MusteriIDb)
        {
            string Sql = "SELECT * FROM musteri WHERE ID= " + MusteriIDb + "";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE MUSTERINO= " + MusteriID
                          + " ORDER BY ADETB ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisbilgigetirERGUN(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE MUSTERINO= " + MusteriID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisbilgigetirabc(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE MUSTERINO= " + MusteriID
                          + " ORDER BY RAFTARIH ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView yerindeyikamafisbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM YERINDEYIKAMA WHERE MUSTERINO= " + MusteriID
                          + " ORDER BY ID ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView baharfisbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM BFISISLE WHERE MUSTERIID= " + MusteriID
                          + " ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView baharfisbilgigetirmusterino(int MUSTERINO)
        {
            string Sql = "SELECT * FROM BFISISLE WHERE MUSTERINO= " + MUSTERINO
                          + " ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView baharfisbilgigetirmusterinoikitarih(int MUSTERINO, DateTime Bastar, DateTime Bittar)
        {
            string Sql = "SELECT * FROM BFISISLE " +
                         " WHERE MUSTERINO= " + MUSTERINO + "" +
                         " AND (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView baharBOSfisbilgigetir()
        {
            string Sql = "SELECT * FROM BFISISLE WHERE MUSTERIID= " + 999999999
                          + " ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView bahardagitimBOSfisbilgigetir()
        {
            string Sql = "SELECT * FROM BMUSTERIDAGITIM WHERE ID= " + 9999999999 +
                           " ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisbilgitumliste()
        {
            string Sql = "SELECT * FROM FISISLE";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView CEKGETIRRRR()
        {
            string Sql = "SELECT * FROM TBLBCEK";

            Adapter = new OleDbDataAdapter(Sql, connER);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView islemkotagetir()
        {
            string Sql = "SELECT * FROM ISLEMKOTA";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gecikmeayargetir()
        {
            string Sql = "SELECT * FROM GECIKMEAYAR";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kotagetir()
        {
            string Sql = "SELECT * FROM KOTA";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView rafb1getir()
        {
            string Sql = "SELECT * FROM RAFB1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView rafb2getir()
        {
            string Sql = "SELECT * FROM RAFB2";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView rafb3getir()
        {
            string Sql = "SELECT * FROM RAFB3";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView musteridetaygetir(int MusteriID)
        {
            string Sql = "SELECT * FROM musteri WHERE ID= " + MusteriID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView afisbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM AFISISLE WHERE FISID= " + MusteriID
                          + " ORDER BY ADET";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView denemefisbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE FISID= " + MusteriID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView BARKODbilgigetir(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE ID= " + MusteriID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView BARKODbilgigetiraa(int MusteriID)
        {
            string Sql = "SELECT * FROM FISISLE WHERE BARKOD= " + MusteriID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView BARKODbilgigetirARAAA(string BARKODNOOOO)
        {
            string Sql = "SELECT TARIH,SAAT,FISNO,SERI,BARKODNO FROM KONTROL WHERE BARKODNO=  " + "'" + BARKODNOOOO + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView bostablogetir()
        {
            string Sql = "SELECT * FROM BOSTABLO";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView denemerap()
        {
            string Sql = "SELECT * FROM musteri ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView yazicirap()
        {
            string Sql = "SELECT * FROM YAZICI ORDER BY DAGTAR,DURUM";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView envanterbak()
        {
            string Sql = "SELECT * FROM FABRIKAENCEK ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView musteribosgetir()
        {
            string Sql = "SELECT * FROM musteri WHERE ID=999999999999";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisislemtumkayitlar()
        {
            string Sql = "SELECT * FROM musteri";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView Vakiftumkayitlar()
        {
            string Sql = "SELECT * FROM VAKIF";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView SMStumkayitlar()
        {
            string Sql = "SELECT * FROM SMS";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisislemtumkayitlarsms()
        {
            string Sql = "SELECT * FROM WebSMSout";

            Adapter = new OleDbDataAdapter(Sql, connSMS);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisislemtumkayitlarcc()
        {
            string Sql = "SELECT * FROM musteri WHERE LEN(CEP)>9";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisislemtumkayitlarccek()
        {
            //  string Sql = "SELECT * FROM musteri WHERE LEN(CEP)>9" +

            string Sql = "   SELECT * " +
                    "   FROM   musteri  " +
                    "   WHERE LEN(CEP)>9 AND ENVANTER=1 AND ESNAFID=0 AND ESNAFIDM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisislemtumkayitlarccbb()
        {
            string Sql = "SELECT Distinct CEP FROM musteri WHERE LEN(CEP)>9";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisislemtumkayitlarccbbSSS(DateTime buguntarM)
        {
            string Sql = "SELECT DISTINCT CEP FROM musteri WHERE LEN(CEP)>9 AND TARIH <  " + "'" + buguntarM + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisislemtumkayitlargropu()
        {
            // string Sql = "   SELECT CEP FROM   musteri  "+                                               
            //              "   GROUP BY CEP " +
            //             "   HAVING LEN(CEP)>9 " ;
            //   string Sql = "  SELECT * FROM musteri a(NOLOCK) WHERE CEP=(SELECT  CEP FROM musteri WHERE ID=a.ID AND LEN(CEP)>9)";

            /*********************
              string Sql = "   SELECT DISTINCT CEP,AD " +
                           "   FROM   musteri  " +
                           "   WHERE LEN(CEP)>9 ";                                            
                **************    */
            //  "   GROUP BY CEP";

            string Sql = "   SELECT DISTINC CEP FROM musteri A WHERE EXITS(SELECT * FROM musteri WHERE LEN(CEP)>9=A.CEP";

            /*

           SELECT * FROM calisanlar

WHERE EXISTS 

(SELECT * FROM atananlar WHERE sicil = gsicil AND ayer = 'KARS');
           */

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView fisileraportumkayitlar()
        {
            string Sql = "SELECT * FROM FISISLE ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView iadegetir(int MID)
        {
            string Sql = "SELECT * FROM IADE WHERE IDNO= " + MID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView PAONAYgetir(int MID)
        {
            string Sql = "SELECT * FROM PAONAY WHERE MUSTERINO= " + MID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView paaramasigetir(int MID)
        {
            string Sql = "SELECT * FROM PAARAMASI WHERE MUSTERINO= " + MID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GELENTELatlas()
        {
            string Sql = "DELETE FROM OZELRAP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView musterisilatlasfisisle()
        {
            string Sql = "DELETE FROM SMS";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView envanterraporgetir(string MID)
        {
            string Sql = "SELECT * FROM ENVANTERDOSYA WHERE MUSTERINO= " + MID;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public void ceppGuncelle(string ID, string cepp)
        {
            OleDbCommand Komut = new OleDbCommand("CEPGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@CEP", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@CEP"].Value = cepp;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yikamakotaGuncelle(int ID, int gunlukkota, int kotafark)
        {
            OleDbCommand Komut = new OleDbCommand("YIKAMAKOTAGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@GUNLUKKOTA", OleDbType.Integer);
            Komut.Parameters.Add("@KOTAFARK", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@GUNLUKKOTA"].Value = gunlukkota;
            Komut.Parameters["@KOTAFARK"].Value = kotafark;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void paketkotaGuncelle(int ID, int gunlukkota, int kotafark)
        {
            OleDbCommand Komut = new OleDbCommand("PAKETKOTAGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@GUNLUKKOTA", OleDbType.Integer);
            Komut.Parameters.Add("@KOTAFARK", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@GUNLUKKOTA"].Value = gunlukkota;
            Komut.Parameters["@KOTAFARK"].Value = kotafark;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void toplamakotaGuncelleERRR(int ID, int gunlukkota, int kotafark)
        {
            OleDbCommand Komut = new OleDbCommand("TOPLAMAKOTAGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@GUNLUKKOTA", OleDbType.Integer);
            Komut.Parameters.Add("@KOTAFARK", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@GUNLUKKOTA"].Value = gunlukkota;
            Komut.Parameters["@KOTAFARK"].Value = kotafark;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fisbilgim2barkodGuncelle(int ID, decimal m2, decimal tutar, string metrekareonay, DateTime ytarih, decimal atutar)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGIKAYDETBARKOD", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@METREKAREONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@YTARIH", OleDbType.Date);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Decimal);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@METREKAREONAY"].Value = metrekareonay;
            Komut.Parameters["@YTARIH"].Value = ytarih;
            Komut.Parameters["@ATUTAR"].Value = atutar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BAHARfisbilgiGuncelleKK(string ID, decimal fiyat, decimal tutaraa, decimal tutarbb, decimal tutarcc)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARFISBILGIKAYDETAABKK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT1", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARA", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARB", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARC", OleDbType.Decimal);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FIYAT1"].Value = fiyat;
            Komut.Parameters["@TUTARA"].Value = tutaraa;
            Komut.Parameters["@TUTARB"].Value = tutarbb;
            Komut.Parameters["@TUTARC"].Value = tutarcc;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fisbilgiGuncelleeski(string ID, decimal fiyat, decimal m2, decimal tutar, string metrekareonay, string noot, string havvuz, string ustab, string parti, DateTime ytarih, string yikamad, decimal aafiyat, decimal atutar, int takipdur, int TAMINDD, DateTime yytarih, string yysaat, int notdurummm)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGIKAYDETAABCCDEFKK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@METREKAREONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@NOOT", OleDbType.VarChar);
            Komut.Parameters.Add("@HAVUZ", OleDbType.Char);
            Komut.Parameters.Add("@USTAB", OleDbType.VarChar);
            Komut.Parameters.Add("@PARTI", OleDbType.Char);
            Komut.Parameters.Add("@YTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YIKAMAD", OleDbType.Char);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@TAKIPDURUMU", OleDbType.Integer);
            Komut.Parameters.Add("@TAMIRIND", OleDbType.Integer);
            Komut.Parameters.Add("@YYTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YIKAMASAAT", OleDbType.Char);
            Komut.Parameters.Add("@ELBILNOT", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@METREKAREONAY"].Value = metrekareonay;
            Komut.Parameters["@NOOT"].Value = noot;
            Komut.Parameters["@HAVUZ"].Value = havvuz;
            Komut.Parameters["@USTAB"].Value = ustab;
            Komut.Parameters["@PARTI"].Value = parti;
            Komut.Parameters["@YTARIH"].Value = ytarih;
            Komut.Parameters["@YIKAMAD"].Value = yikamad;
            Komut.Parameters["@AFIYAT"].Value = aafiyat;
            Komut.Parameters["@ATUTAR"].Value = atutar;
            Komut.Parameters["@TAKIPDURUMU"].Value = takipdur;
            Komut.Parameters["@TAMIRIND"].Value = TAMINDD;
            Komut.Parameters["@YYTARIH"].Value = yytarih;
            Komut.Parameters["@YIKAMASAAT"].Value = yysaat;
            Komut.Parameters["@ELBILNOT"].Value = notdurummm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fisbilgiGuncelleadetbe(string ID, string ADETBBBB)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGIKAYDETAABCCDEFKK12345", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ADETB", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ADETB"].Value = ADETBBBB;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fisbilgiGuncelle(string ID, decimal fiyat, decimal m2, decimal tutar, string metrekareonay, string noot, string havvuz, string ustab, string parti, DateTime ytarih, string yikamad, decimal aafiyat, decimal atutar, int takipdur, int TAMINDD, DateTime yytarih, string yysaat, int notdurummm, string ADETBBBB)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGIKAYDETAABCCDEFKK12", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@METREKAREONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@NOOT", OleDbType.VarChar);
            Komut.Parameters.Add("@HAVUZ", OleDbType.Char);
            Komut.Parameters.Add("@USTAB", OleDbType.VarChar);
            Komut.Parameters.Add("@PARTI", OleDbType.Char);
            Komut.Parameters.Add("@YTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YIKAMAD", OleDbType.Char);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@TAKIPDURUMU", OleDbType.Integer);
            Komut.Parameters.Add("@TAMIRIND", OleDbType.Integer);
            Komut.Parameters.Add("@YYTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YIKAMASAAT", OleDbType.Char);
            Komut.Parameters.Add("@ELBILNOT", OleDbType.Integer);
            Komut.Parameters.Add("@ADETB", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@METREKAREONAY"].Value = metrekareonay;
            Komut.Parameters["@NOOT"].Value = noot;
            Komut.Parameters["@HAVUZ"].Value = havvuz;
            Komut.Parameters["@USTAB"].Value = ustab;
            Komut.Parameters["@PARTI"].Value = parti;
            Komut.Parameters["@YTARIH"].Value = ytarih;
            Komut.Parameters["@YIKAMAD"].Value = yikamad;
            Komut.Parameters["@AFIYAT"].Value = aafiyat;
            Komut.Parameters["@ATUTAR"].Value = atutar;
            Komut.Parameters["@TAKIPDURUMU"].Value = takipdur;
            Komut.Parameters["@TAMIRIND"].Value = TAMINDD;
            Komut.Parameters["@YYTARIH"].Value = yytarih;
            Komut.Parameters["@YIKAMASAAT"].Value = yysaat;
            Komut.Parameters["@ELBILNOT"].Value = notdurummm;
            Komut.Parameters["@ADETB"].Value = ADETBBBB;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void esnaafGuncelle(string ID, string esnaff, string tell, string cepp, string serviss, string adress, string add, string parola, string semmt, int ssira, string mahh, int msiraa, string servis2, int ssiraiki, int ssirauc)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFLGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAF", OleDbType.VarChar);
            Komut.Parameters.Add("@TEL", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.VarChar);
            Komut.Parameters.Add("@PAROLA", OleDbType.VarChar);
            Komut.Parameters.Add("@SEMT", OleDbType.VarChar);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAH", OleDbType.VarChar);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESNAF"].Value = esnaff;
            Komut.Parameters["@TEL"].Value = tell;
            Komut.Parameters["@CEP"].Value = cepp;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@AD"].Value = add;
            Komut.Parameters["@PAROLA"].Value = parola;
            Komut.Parameters["@SEMT"].Value = semmt;
            Komut.Parameters["@SSIRA"].Value = ssira;
            Komut.Parameters["@MAH"].Value = mahh;
            Komut.Parameters["@MSIRA"].Value = msiraa;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@SSIRAIKI"].Value = ssiraiki;
            Komut.Parameters["@SSIRAUC"].Value = ssirauc;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yyikamafisbilgiGuncelle(string ID, decimal fiyat, decimal m2, decimal tutar, string metrekareonay, decimal aafiyat, decimal atutar)
        {
            OleDbCommand Komut = new OleDbCommand("YYIKAMAFISBILGIKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@ONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Decimal);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@ONAY"].Value = metrekareonay;
            Komut.Parameters["@AFIYAT"].Value = aafiyat;
            Komut.Parameters["@ATUTAR"].Value = atutar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliisteGuncelle(string ID, float fiyat, float m2, float tutar, string metrekareonay, string noot, string havvuz, string ustab, string parti, DateTime ytarih, string yikamad, float atutar)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGIKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@M2", OleDbType.Single);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@METREKAREONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@NOOT", OleDbType.VarChar);
            Komut.Parameters.Add("@HAVUZ", OleDbType.Char);
            Komut.Parameters.Add("@USTAB", OleDbType.VarChar);
            Komut.Parameters.Add("@PARTI", OleDbType.Char);
            Komut.Parameters.Add("@YTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YIKAMAD", OleDbType.Char);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Single);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@METREKAREONAY"].Value = metrekareonay;
            Komut.Parameters["@NOOT"].Value = noot;
            Komut.Parameters["@HAVUZ"].Value = havvuz;
            Komut.Parameters["@USTAB"].Value = ustab;
            Komut.Parameters["@PARTI"].Value = parti;
            Komut.Parameters["@YTARIH"].Value = ytarih;
            Komut.Parameters["@YIKAMAD"].Value = yikamad;
            Komut.Parameters["@ATUTAR"].Value = atutar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void envantercheck(int ID, int envanterdurum, string durumonayalayn, DateTime edurumtar)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERCHECK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTERDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EDURUMONAY", OleDbType.Char);
            Komut.Parameters.Add("@EDURUMTAR", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ENVANTERDURUM"].Value = envanterdurum;
            Komut.Parameters["@EDURUMONAY"].Value = durumonayalayn;
            Komut.Parameters["@EDURUMTAR"].Value = edurumtar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliisteguncellefabrika(int ID, int oanyy, string kimonay, DateTime onaytar, string onaysaat, string aciklamaa)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEGUNFAB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ONAY", OleDbType.Integer);
            Komut.Parameters.Add("@KIMONAY", OleDbType.Char);
            Komut.Parameters.Add("@ONAYTARIH", OleDbType.Date);
            Komut.Parameters.Add("@ONAYSAAT", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ONAY"].Value = oanyy;
            Komut.Parameters["@KIMONAY"].Value = kimonay;
            Komut.Parameters["@ONAYTARIH"].Value = onaytar;
            Komut.Parameters["@ONAYSAAT"].Value = onaysaat;
            Komut.Parameters["@ACIKLAMA"].Value = aciklamaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliisteguncellemerkez(int ID, string fisno, string serii, DateTime istar, string nottt, string ekleyen, string eksaat)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEGUNMRK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@ISTARIH", OleDbType.Date);
            Komut.Parameters.Add("@NOTTT", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = serii;
            Komut.Parameters["@ISTARIH"].Value = istar;
            Komut.Parameters["@NOTTT"].Value = nottt;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKSAAT"].Value = eksaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void halihazirguncelle(int ID, int musnooo)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEGUNHAZIR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@HAZIRDURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@HAZIRDURUM"].Value = musnooo;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void ergunhesapal(int ID, int durumm, string islem, DateTime tarihh)
        {
            OleDbCommand Komut = new OleDbCommand("ERGUNHESAPP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ERGUNBARDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@ERGUNBARISLEM", OleDbType.Char);
            Komut.Parameters.Add("@ERGUNBARTARIH", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ERGUNBARDURUM"].Value = durumm;
            Komut.Parameters["@ERGUNBARISLEM"].Value = islem;
            Komut.Parameters["@ERGUNBARTARIH"].Value = tarihh;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yenienvanter(int ID, int envanter, string envanislem, float entutar, string enonay, string sofor, string mavin, DateTime envantarih)
        {
            OleDbCommand Komut = new OleDbCommand("YENIENVANTER", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTER", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@ENTUTAR", OleDbType.Single);
            Komut.Parameters.Add("@ENONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@TESOFOR", OleDbType.VarChar);
            Komut.Parameters.Add("@TEMAVIN", OleDbType.VarChar);
            Komut.Parameters.Add("@ENVANTERTAR", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ENVANTER"].Value = envanter;
            Komut.Parameters["@ENVANISLEM"].Value = envanislem;
            Komut.Parameters["@ENTUTAR"].Value = entutar;
            Komut.Parameters["@ENONAY"].Value = enonay;
            Komut.Parameters["@TESOFOR"].Value = sofor;
            Komut.Parameters["@TEMAVIN"].Value = mavin;
            Komut.Parameters["@ENVANTERTAR"].Value = envantarih;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void sonyenienvanter(int ID, int ssenvanter, string envnanterad, DateTime tarihh, string saatt)
        {
            OleDbCommand Komut = new OleDbCommand("SONYENIENVANTER12", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESONONAY", OleDbType.Integer);
            Komut.Parameters.Add("@ESONONAYAD", OleDbType.VarChar);
            Komut.Parameters.Add("@SONENVANTERTARIH", OleDbType.Date);
            Komut.Parameters.Add("@SONENVANTERSAAT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESONONAY"].Value = ssenvanter;
            Komut.Parameters["@ESONONAYAD"].Value = envnanterad;
            Komut.Parameters["@SONENVANTERTARIH"].Value = tarihh;
            Komut.Parameters["@SONENVANTERSAAT"].Value = saatt;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void giriscikiskaydet(string kullanici, DateTime tarihh, string saatt, string girisss)
        {
            OleDbCommand Komut = new OleDbCommand("GIRISCIKISKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@KULLANICI", OleDbType.VarChar);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@GIRIS", OleDbType.Char);

            Komut.Parameters["@KULLANICI"].Value = kullanici;
            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@SAAT"].Value = saatt;
            Komut.Parameters["@GIRIS"].Value = girisss;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void barkodbaskaydet(int BARKODDD)
        {
            OleDbCommand Komut = new OleDbCommand("BARKODBASKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@BARKODD", OleDbType.Integer);

            Komut.Parameters["@BARKODD"].Value = BARKODDD;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void EXPERTIZKAYDETGUNCELLE(int expertiz, string expertiznot)
        {
            OleDbCommand Komut = new OleDbCommand("EXPERTIZGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@ID", OleDbType.VarChar);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@GIRIS", OleDbType.Char);

            // Komut.Parameters["@KULLANICI"].Value = kullanici;
            // Komut.Parameters["@TARIH"].Value = tarihh;
            // Komut.Parameters["@SAAT"].Value = saatt;
            // Komut.Parameters["@GIRIS"].Value = girisss;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void esnafyenienvanter(int ID, int esnafc, DateTime esnafctar, string esnafkaptatan)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFYENIENVANTER", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFC", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFCTAR", OleDbType.Date);
            Komut.Parameters.Add("@ESNAFKAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESNAFC"].Value = esnafc;
            Komut.Parameters["@ESNAFCTAR"].Value = esnafctar;
            Komut.Parameters["@ESNAFKAPATAN"].Value = esnafkaptatan;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void toplamadagitimraporekle(int ID, int durummm, DateTime listetar, string listeekleyen, DateTime listeektarih, string listeeksaat, string listeislem)
        {
            OleDbCommand Komut = new OleDbCommand("TOPLAMARANDEVUEKLEA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@LISTEDUR", OleDbType.Integer);
            Komut.Parameters.Add("@LISTETAR", OleDbType.Date);
            Komut.Parameters.Add("@LISTEEKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@LISTEEKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@LISTEEKSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@LISTEISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@LISTEDURA", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@LISTEDUR"].Value = durummm;
            Komut.Parameters["@LISTETAR"].Value = listetar;
            Komut.Parameters["@LISTEEKLEYEN"].Value = listeekleyen;
            Komut.Parameters["@LISTEEKTARIH"].Value = listeektarih;
            Komut.Parameters["@LISTEEKSAAT"].Value = listeeksaat;
            Komut.Parameters["@LISTEISLEM"].Value = listeislem;
            Komut.Parameters["@LISTEDURA"].Value = Convert.ToInt32(0);

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void MusteriGuncelle(int ID, string ad, string soyad, string tel1, string tel2, string cep, string adres, string not, int fisno, string seri, DateTime ttarih, int durum, string asofor, string amavin, string amavin1, DateTime alistar)
        {
            OleDbCommand Komut = new OleDbCommand("MUSTERIGUNB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@FISNO", OleDbType.Integer);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EALANS", OleDbType.VarChar);
            Komut.Parameters.Add("@EALANM", OleDbType.VarChar);
            Komut.Parameters.Add("@EALANM1", OleDbType.VarChar);
            Komut.Parameters.Add("@ADRESATAR", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@NOT"].Value = not;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@TTARIH"].Value = ttarih;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@EALANS"].Value = asofor;
            Komut.Parameters["@EALANM"].Value = amavin;
            Komut.Parameters["@EALANM1"].Value = amavin1;
            Komut.Parameters["@ADRESATAR"].Value = alistar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void denemeguncelle(int ID, int durumm)
        {
            OleDbCommand Komut = new OleDbCommand("DENEMEGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@BEKLEYENDURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@BEKLEYENDURUM"].Value = durumm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void pazarlamabosalt(int ID, int durumm)
        {
            OleDbCommand Komut = new OleDbCommand("PAZARLAMABOSALT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@CIKTI", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@CIKTI"].Value = durumm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void denemeguncellemusteri(int ID, string semtt, string mahlle)
        {
            OleDbCommand Komut = new OleDbCommand("DENEMEGUNMUS", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SEMT", OleDbType.Char);
            Komut.Parameters.Add("@MAHALLE", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SEMT"].Value = semtt;
            Komut.Parameters["@MAHALLE"].Value = mahlle;



            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KALANGUNguncelle(int ID, string kalangunnn)
        {
            OleDbCommand Komut = new OleDbCommand("KALANGUNGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KALANGUNA", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@KALANGUNA"].Value = kalangunnn;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KAMPANYAKALDir(int ID, int durumm, int durum22)
        {
            OleDbCommand Komut = new OleDbCommand("KAMPANYAKALDIR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KAMPANYA", OleDbType.Integer);
            Komut.Parameters.Add("@KAMPANYAGELEN", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@KAMPANYA"].Value = durumm;
            Komut.Parameters["@KAMPANYAGELEN"].Value = durum22;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KAMPANYasmsduzenle(int ID, string smsss)
        {
            OleDbCommand Komut = new OleDbCommand("SMSDUZEN", connSMS);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@id", OleDbType.Integer);
            Komut.Parameters.Add("@status", OleDbType.VarChar);

            Komut.Parameters["@id"].Value = ID;
            Komut.Parameters["@status"].Value = smsss;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void telefoncevaplaKK(int IDD, int cevapp, string cevaplayan)
        {
            OleDbCommand Komut = new OleDbCommand("TELEFONCEVAPLKK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@CEVAP", OleDbType.Integer);
            Komut.Parameters.Add("@CEVAPLAYAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@CEVAP"].Value = cevapp;
            Komut.Parameters["@CEVAPLAYAN"].Value = cevaplayan;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void telefoncevapla(string rasgele, int cevapp, string cevaplayan)
        {
            OleDbCommand Komut = new OleDbCommand("TELEFONCEVAPLA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@RASGELE", OleDbType.Char);
            Komut.Parameters.Add("@CEVAP", OleDbType.Integer);
            Komut.Parameters.Add("@CEVAPLAYAN", OleDbType.Char);

            Komut.Parameters["@RASGELE"].Value = rasgele;
            Komut.Parameters["@CEVAP"].Value = cevapp;
            Komut.Parameters["@CEVAPLAYAN"].Value = cevaplayan;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void Servisduzenle(int ID, string serviss)
        {
            OleDbCommand Komut = new OleDbCommand("SERVIS2GUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS2"].Value = serviss;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void RAFB1ERGUNduzenle(int ID, string serviss)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB1", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = Convert.ToInt32(0);
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFB2ERGUNduzenle(int ID, string serviss)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB2", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = Convert.ToInt32(0);
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFB3ERGUNduzenle(int ID, string serviss)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB3", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = Convert.ToInt32(0);
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFB4ERGUNduzenle(int ID, string serviss)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB4", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = Convert.ToInt32(0);
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void RAFkaydetfisisle(int ID, string serviss, DateTime tarihh, string saat, int rafdurum)
        {
            OleDbCommand Komut = new OleDbCommand("RAFKAYDETFISISLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@RAFNO", OleDbType.Char);
            Komut.Parameters.Add("@RAFTARIH", OleDbType.Date);
            Komut.Parameters.Add("@RAFSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@RAFDURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@RAFNO"].Value = serviss;
            Komut.Parameters["@RAFTARIH"].Value = tarihh;
            Komut.Parameters["@RAFSAAT"].Value = saat;
            Komut.Parameters["@RAFDURUM"].Value = rafdurum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFEKLEB1(int ID, string serviss, string musterino, string barkodno, string fisno, string seri, int durum, string haliadet)
        {
            OleDbCommand Komut = new OleDbCommand("RAFB1EKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@BARKODNO"].Value = barkodno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@HALIADET"].Value = haliadet;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFEKLEB2(int ID, string serviss, string musterino, string barkodno, string fisno, string seri, int durum, string haliadet)
        {
            OleDbCommand Komut = new OleDbCommand("RAFB2EKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@BARKODNO"].Value = barkodno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@HALIADET"].Value = haliadet;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFEKLEB3(int ID, string serviss, string musterino, string barkodno, string fisno, string seri, int durum, string haliadet)
        {
            OleDbCommand Komut = new OleDbCommand("RAFB3EKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@BARKODNO"].Value = barkodno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@HALIADET"].Value = haliadet;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFEKLEB4(int ID, string serviss, string musterino, string barkodno, string fisno, string seri, int durum, string haliadet)
        {
            OleDbCommand Komut = new OleDbCommand("RAFB4EKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@BARKODNO"].Value = barkodno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@HALIADET"].Value = haliadet;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void RAFEKLEDEPO(int ID, string serviss, string musterino, string barkodno, string fisno, string seri, int durum, string haliadet)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDEPOEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@BARKODNO"].Value = barkodno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@DURUM"].Value = durum;
            Komut.Parameters["@HALIADET"].Value = haliadet;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void envantercheckkaldir(int ID, int durumm)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERCHEKALDIR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTERDURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ENVANTERDURUM"].Value = durumm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void Tahsilathesapkapat(int ID, int durumm, DateTime ktarih, string kapatann)
        {
            OleDbCommand Komut = new OleDbCommand("TAHKAPAT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@KTARIH", OleDbType.Date);
            Komut.Parameters.Add("@KAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DURUM"].Value = durumm;
            Komut.Parameters["@KTARIH"].Value = ktarih;
            Komut.Parameters["@KAPATAN"].Value = kapatann;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BmusteriTahsilathesapkapat(int ID, int durumm, DateTime ktarih, string kapatann)
        {
            OleDbCommand Komut = new OleDbCommand("BMUSTERITAHKAPAT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@KAPAMATAR", OleDbType.Date);
            Komut.Parameters.Add("@KAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DURUM"].Value = durumm;
            Komut.Parameters["@KAPAMATAR"].Value = ktarih;
            Komut.Parameters["@KAPATAN"].Value = kapatann;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BmusteriDAGkapat(int ID, int durumm, DateTime ktarih, string kapatann)
        {
            OleDbCommand Komut = new OleDbCommand("BMUSTERIDAGKAPAT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@KAPAMATAR", OleDbType.Date);
            Komut.Parameters.Add("@KAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DURUM"].Value = durumm;
            Komut.Parameters["@KAPAMATAR"].Value = ktarih;
            Komut.Parameters["@KAPATAN"].Value = kapatann;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void Esnafhesapkapat(int IDd, int ENVANTER, int durumm, DateTime ktarih, string kapatann)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFKAPATB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTER", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@ESNAFC", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFCTAR", OleDbType.Date);
            Komut.Parameters.Add("@ESNAFKAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDd;
            Komut.Parameters["@ENVANTER"].Value = ENVANTER;
            Komut.Parameters["@ENVANISLEM"].Value = "PARASI ALINDI";
            Komut.Parameters["@ESNAFC"].Value = durumm;
            Komut.Parameters["@ESNAFCTAR"].Value = ktarih;
            Komut.Parameters["@ESNAFKAPATAN"].Value = kapatann;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void Esnafhesapkapatkapaccc(int IDd, int ENVANTER, DateTime ktarih)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFKAPATBCC", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFCKAPA", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFCKAPATARIH", OleDbType.Date);

            Komut.Parameters["@ID"].Value = IDd;
            Komut.Parameters["@ESNAFCKAPA"].Value = ENVANTER;
            Komut.Parameters["@ESNAFCKAPATARIH"].Value = ktarih;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void Musterihesapkapat(int IDdd, int durumm, DateTime ktarih, string kapatann)
        {
            OleDbCommand Komut = new OleDbCommand("MUSKAPAT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFC", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFCTAR", OleDbType.Date);
            Komut.Parameters.Add("@ESNAFKAPATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDdd;
            Komut.Parameters["@ESNAFC"].Value = durumm;
            Komut.Parameters["@ESNAFCTAR"].Value = ktarih;
            Komut.Parameters["@ESNAFKAPATAN"].Value = kapatann;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fissizMusteriGuncelle(int ID, string ad, string soyad, string tel1, string tel2, string cep, string adres, string not)
        {
            OleDbCommand Komut = new OleDbCommand("FISSIZMUSTERIGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@NOT"].Value = not;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void iptalL(int ID, DateTime ttari, int ipptal, string iptelnot, string iptaleden)
        {
            OleDbCommand Komut = new OleDbCommand("MUSIPTAL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);
            Komut.Parameters.Add("@IPTAL", OleDbType.Integer);
            Komut.Parameters.Add("@IPTALNOT", OleDbType.VarChar);
            Komut.Parameters.Add("@IPTALEDEN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TTARIH"].Value = ttari;
            Komut.Parameters["@IPTAL"].Value = ipptal;
            Komut.Parameters["@IPTALNOT"].Value = iptelnot;
            Komut.Parameters["@IPTALEDEN"].Value = iptaleden;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void bahardagitim(int ID, int Dagitimm, DateTime dagtarihhh, string dagatan, DateTime dagtar, string dagsaat)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARDAGKAYDETAA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGITIM", OleDbType.Integer);
            Komut.Parameters.Add("@DAGTARIH", OleDbType.Date);
            Komut.Parameters.Add("@DAGATAN", OleDbType.Char);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@DAGSAAT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGITIM"].Value = Dagitimm;
            Komut.Parameters["@DAGTARIH"].Value = dagtarihhh;
            Komut.Parameters["@DAGATAN"].Value = dagatan;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@DAGSAAT"].Value = dagsaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void bahardagitimCCC(int ID, int Dagitimm, DateTime dagtarihhh, string dagatan, DateTime dagtar, string dagsaat)
        {
            //  public void bahardagitimCCC(int ID, int Dagitimmt)

            OleDbCommand Komut = new OleDbCommand("BAHARDAGKAYDETAACCC", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGITIM", OleDbType.Integer);
            Komut.Parameters.Add("@DAGTARIH", OleDbType.Date);
            Komut.Parameters.Add("@DAGATAN", OleDbType.Char);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@DAGSAAT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGITIM"].Value = Dagitimm;
            Komut.Parameters["@DAGTARIH"].Value = dagtarihhh;
            Komut.Parameters["@DAGATAN"].Value = dagatan;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@DAGSAAT"].Value = dagsaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void smsgonderguncelle(int ID, int durumm, string donenid)
        {
            OleDbCommand Komut = new OleDbCommand("SMSGONGUNCELLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@GONDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@DONENID", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@GONDURUM"].Value = durumm;
            Komut.Parameters["@DONENID"].Value = donenid;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void olcumkaydet(DateTime tarih, string saat, string fisno, string seri, string haliad, string olcen, decimal m2)
        {
            OleDbCommand Komut = new OleDbCommand("OLCUMKAYDETM2", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@OLCEN", OleDbType.Char);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);

            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@SAAT"].Value = saat;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@OLCEN"].Value = olcen;
            Komut.Parameters["@M2"].Value = m2;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void ergunfiyatguncelle(int ıdd, decimal fiy, decimal afiyt)
        {
            OleDbCommand Komut = new OleDbCommand("FIYATGUNCELERGUN12", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT", OleDbType.Decimal);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Decimal);

            Komut.Parameters["@ID"].Value = ıdd;
            Komut.Parameters["@FIYAT"].Value = fiy;
            Komut.Parameters["@AFIYAT"].Value = afiyt;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }




        public void musteritakipkaydet(int musterino, string fisno, string serii, decimal tutarcc, decimal iskontoo, decimal topptutarr, decimal esnaftutar, string ekleyen, DateTime tarihh, string saat)
        {
            OleDbCommand Komut = new OleDbCommand("MUSTERITAKIPKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@MUSTERINO", OleDbType.Integer);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@ISKONTO", OleDbType.Decimal);
            Komut.Parameters.Add("@TOPTUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@ESNAFTUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);

            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = serii;
            Komut.Parameters["@TUTAR"].Value = tutarcc;
            Komut.Parameters["@ISKONTO"].Value = iskontoo;
            Komut.Parameters["@TOPTUTAR"].Value = topptutarr;
            Komut.Parameters["@ESNAFTUTAR"].Value = esnaftutar;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@SAAT"].Value = saat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void esnafaktar(int ID, int esnafiD, int esnafiDM)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFAKTAR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFIDM", OleDbType.Integer);


            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESNAFID"].Value = esnafiD;
            Komut.Parameters["@ESNAFIDM"].Value = esnafiDM;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void esnafayir(int ID, int on, float toptut, int oran, float orantut, float atutar)
        {
            OleDbCommand Komut = new OleDbCommand("TUTARKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FABONAY", OleDbType.Integer);
            Komut.Parameters.Add("@TOPTUTAR", OleDbType.Single);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@ORANTUTAR", OleDbType.Single);
            Komut.Parameters.Add("@ATUTAR", OleDbType.Single);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FABONAY"].Value = on;
            Komut.Parameters["@TOPTUTAR"].Value = toptut;
            Komut.Parameters["@ISORAN"].Value = oran;
            Komut.Parameters["@ORANTUTAR"].Value = orantut;
            Komut.Parameters["@ATUTAR"].Value = atutar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void ergunenvanterdus(int ID, int envanter)
        {
            OleDbCommand Komut = new OleDbCommand("ERGUNENVANTERDUS", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTER", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ENVANTER"].Value = envanter;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fabonaykaldir(int ID, int envanter)
        {
            OleDbCommand Komut = new OleDbCommand("FABONAYKALDIR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FABONAY", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@FABONAY"].Value = envanter;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void durumkaldir(int ID, int envanter)
        {
            OleDbCommand Komut = new OleDbCommand("DURUMKALDIR", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DURUM"].Value = envanter;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void envanterackapat(int ID, int durum)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERACKAPAT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DURUM"].Value = durum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void envanterkaydet(string musno, string fisno, string seri, DateTime tarih, string ekleyen)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTEREKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);

            Komut.Parameters["@MUSTERINO"].Value = musno;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void onayatutarkaydet(int ID, float atutar, int durum)
        {
            OleDbCommand Komut = new OleDbCommand("ONAYATUTARKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TUTAR"].Value = atutar;
            Komut.Parameters["@DURUM"].Value = durum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }


        public void agonderkaydet(int ID, int durum, string gonderen, DateTime gontar)
        {
            OleDbCommand Komut = new OleDbCommand("AGONDERKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@GONDER", OleDbType.Integer);
            Komut.Parameters.Add("@GONDEREN", OleDbType.Char);
            Komut.Parameters.Add("@GONTAR", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@GONDER"].Value = durum;
            Komut.Parameters["@GONDEREN"].Value = gonderen;
            Komut.Parameters["@GONTAR"].Value = gontar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void agonderkaydetkontroll(string barkodnoo, string fisno, string seri, DateTime tarih, string saat)
        {
            OleDbCommand Komut = new OleDbCommand("KONTROLKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);

            Komut.Parameters["@BARKODNO"].Value = barkodnoo;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@SAAT"].Value = saat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void atutarkaydet(int ID, float atutar)
        {
            OleDbCommand Komut = new OleDbCommand("ATUTARKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TUTAR"].Value = atutar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void indirimkaydet(int ID, int on, float orantut)
        {
            OleDbCommand Komut = new OleDbCommand("INDIRIMKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@ORANTUTAR", OleDbType.Single);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ISORAN"].Value = on;
            Komut.Parameters["@ORANTUTAR"].Value = orantut;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void fisbilgiG(string ID, string tekrar)
        {
            OleDbCommand Komut = new OleDbCommand("FISBILGITEKRARKA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TEKRAR"].Value = tekrar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void odemeodendikaydetnot(string ID, string odeyenEEE)
        {
            OleDbCommand Komut = new OleDbCommand("ERGUNNOOTDUZELT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@NOOT", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@NOOT"].Value = odeyenEEE;


            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void odemeodendikaydet(string ID, int odemee, string odeyen, DateTime odemetarih)
        {
            OleDbCommand Komut = new OleDbCommand("ODEMEKAYDETDUZELT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ODEME", OleDbType.Integer);
            Komut.Parameters.Add("@ODEYEN", OleDbType.Char);
            Komut.Parameters.Add("@ODEMETARIH", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ODEME"].Value = odemee;
            Komut.Parameters["@ODEYEN"].Value = odeyen;
            Komut.Parameters["@ODEMETARIH"].Value = odemetarih;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void Dagitimlistekaydet(string ID, string servis, string dagonay, DateTime dagtar, string yeninot, string yeniadres, string DAGATNNN, string DAGSAATT, string islemm)
        {
            OleDbCommand Komut = new OleDbCommand("DAGITIMKAYDETBC", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@DAGONAY", OleDbType.Integer);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@YENINOT", OleDbType.VarChar);
            Komut.Parameters.Add("@YENIADRES", OleDbType.VarChar);
            Komut.Parameters.Add("@DAGATAN", OleDbType.Char);
            Komut.Parameters.Add("@DAGSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@LISTEISLEM", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@DAGONAY"].Value = dagonay;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@YENINOT"].Value = yeninot;
            Komut.Parameters["@YENIADRES"].Value = yeniadres;
            Komut.Parameters["@DAGATAN"].Value = DAGATNNN;
            Komut.Parameters["@DAGSAAT"].Value = DAGSAATT;
            Komut.Parameters["@LISTEISLEM"].Value = islemm;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void yeniDagitimlistekaydet(string ID, int dagonay, DateTime dagtar, string DAGATNNN, string DAGSAATT, string islemm)
        {
            OleDbCommand Komut = new OleDbCommand("YENIDAGITIMKAYDETBC", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGONAY", OleDbType.Integer);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@DAGATAN", OleDbType.Char);
            Komut.Parameters.Add("@DAGSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@LISTEISLEM", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGONAY"].Value = dagonay;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@DAGATAN"].Value = DAGATNNN;
            Komut.Parameters["@DAGSAAT"].Value = DAGSAATT;
            Komut.Parameters["@LISTEISLEM"].Value = islemm;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void envanterguncelle(string ID, string envanter, string envanis, float entutar, string enonay, DateTime tar, string ealans, string ealanm, string ealanm1)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERGUNCEL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANTER", OleDbType.Integer);
            Komut.Parameters.Add("@ENVANISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@ENTUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@ENONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@ENTAR", OleDbType.Date);
            Komut.Parameters.Add("@EALANS", OleDbType.VarChar);
            Komut.Parameters.Add("@EALANM", OleDbType.VarChar);
            Komut.Parameters.Add("@EALANM1", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ENVANTER"].Value = envanter;
            Komut.Parameters["@ENVANISLEM"].Value = envanis;
            Komut.Parameters["@ENTUTAR"].Value = entutar;
            Komut.Parameters["@ENONAY"].Value = enonay;
            Komut.Parameters["@ENTAR"].Value = tar;
            Komut.Parameters["@EALANS"].Value = ealans;
            Komut.Parameters["@EALANM"].Value = ealanm;
            Komut.Parameters["@EALANM1"].Value = ealanm1;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void tahsilguncelle(string ID, float tutar, string makbuz, DateTime tar, string taheden, string aciklama)
        {
            OleDbCommand Komut = new OleDbCommand("TAHGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@MAKBUZ", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@TAHEDEN", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@MAKBUZ"].Value = makbuz;
            Komut.Parameters["@TARIH"].Value = tar;
            Komut.Parameters["@TAHEDEN"].Value = taheden;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void sonenvanterguncelle(string ID, string esononay, string esononayad)
        {
            OleDbCommand Komut = new OleDbCommand("SONENVANTERGUNCEL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESONONAY", OleDbType.Integer);
            Komut.Parameters.Add("@ESONONAYAD", OleDbType.VarChar);


            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESONONAY"].Value = esononay;
            Komut.Parameters["@ESONONAYAD"].Value = esononayad;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void KayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("KAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void halifiyatKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("HALIFIYATKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void VAKIFKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("VAKIFSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void yerindeyikamaKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("YERINDEKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void sysKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("SYSKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void b3sysKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("B3SYSKAYITSIL]", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void b2sysKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("[B2SYSKAYITSIL]", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void b1sysKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("B1SYSKAYITSIL]", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void TAkipKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("TAKIPKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void musteriTAkipKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("MUSTERITAKIPKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void odemeKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("ODEMEKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void baharKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void baharKayitSilhali(int id)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARKAYITSILHALI", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void KASAKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void KASAKayitSilatipi(int id)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYITSILATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void KayitSilcikanservis(int id)
        {
            OleDbCommand Komut = new OleDbCommand("CIKANSERVISKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void yikamapersonelsil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("YIKAMASERVISSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void paketlemepersonelsil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("PAKETLEMESIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void toplayanpersonelsil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("TOPLAYANSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void alkkategoriKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("KATKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void alkkategoriKayitSilatipi(int id)
        {
            OleDbCommand Komut = new OleDbCommand("KATKAYITSILATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void gideralkkategoriKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKATKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void gideralkkategoriKayitSilatipi(int id)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKATKAYITSILATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void HaliadKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("HALIADKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void HaliislemKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISLEMKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void yazrapsSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("YAZSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void haliisteKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void ergunKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("ERGUNKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void mahalleKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("MAHALLEKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void musterigunn(string idd)
        {
            {
                OleDbCommand Komut = new OleDbCommand("musteriGUNCC", conn);
                Komut.CommandType = CommandType.StoredProcedure;
                Komut.Parameters.Add("@ID", OleDbType.Integer);
                Komut.Parameters.Add("@FISNO", OleDbType.Integer);
                Komut.Parameters.Add("@SERI", OleDbType.Char);
                Komut.Parameters.Add("@DURUM", OleDbType.Integer);

                Komut.Parameters["@ID"].Value = Convert.ToInt32(idd);
                Komut.Parameters["@FISNO"].Value = Convert.ToInt32(0);
                Komut.Parameters["@SERI"].Value = " ";
                Komut.Parameters["@DURUM"].Value = Convert.ToInt32(0);

                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
        }
        public void envanterSil(string musterinooo)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters["@MUSTERINO"].Value = musterinooo;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void aKayitSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("AKAYITSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void afisSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("AFISSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void TahsilSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("TAHSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void personelSil(int id)
        {
            OleDbCommand Komut = new OleDbCommand("PERSIL", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters["@ID"].Value = id;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void tabloesnafiyatkay(int ee, int em, string haliad, string islemm, decimal fiyatt, decimal afiyatt)
        {
            OleDbCommand Komut = new OleDbCommand("WEBFIYATTANIM", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@E", OleDbType.Integer);
            Komut.Parameters.Add("@EM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIAD", OleDbType.VarChar);
            Komut.Parameters.Add("@ISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Single);

            Komut.Parameters["@E"].Value = ee;
            Komut.Parameters["@EM"].Value = em;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islemm;
            Komut.Parameters["@FIYAT"].Value = fiyatt;
            Komut.Parameters["@AFIYAT"].Value = afiyatt;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void arabaekle(DateTime tarihh, string servis, string isimm, int durumm, string iscep, string kcep, string plakaa)
        {
            OleDbCommand Komut = new OleDbCommand("ARABAEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@ISIM", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@ISCEP", OleDbType.Char);
            Komut.Parameters.Add("@KCEP", OleDbType.Char);
            Komut.Parameters.Add("@PLAKA", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@ISIM"].Value = isimm;
            Komut.Parameters["@DURUM"].Value = durumm;
            Komut.Parameters["@ISCEP"].Value = iscep;
            Komut.Parameters["@KCEP"].Value = kcep;
            Komut.Parameters["@PLAKA"].Value = plakaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void baharDagitimlisteiptal(string ID, int dagonayy)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARDAGITIMIPTALB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGITIM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGITIM"].Value = dagonayy;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();

        }
        public void Dagitimlisteiptal(string ID, string dagonay, DateTime dagtar, string eltesdur)
        {
            OleDbCommand Komut = new OleDbCommand("DAGITIMIPTALB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGONAY", OleDbType.Integer);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@ELTESDURUM", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGONAY"].Value = dagonay;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@ELTESDURUM"].Value = eltesdur;

            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }
        public void Siragun(string ID, string Sira)
        {
            OleDbCommand Komut = new OleDbCommand("SIRAGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@DAGITIMSIRA", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@DAGITIMSIRA"].Value = Sira;
            try
            {
                Komut.Connection.Open();
                Komut.ExecuteNonQuery();
                Komut.Connection.Close();
            }
            catch
            {
                Komut.Connection.Close();
            }
        }

        public DataView hazirListesiGetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE FABONAY=1 AND IPTAL=0 AND DAGONAY=0 AND ENVANTER=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView SMSlistesiGetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM SMS " +
                         "   WHERE GONDURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView DagitimListesiGetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE DURUM=1 AND FABONAY=1 AND DAGONAY=0 AND ENVANTER=0 AND IPTAL=0 AND BEKLEYENDURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView DagitimListesiGetircc()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE DURUM=1 AND FABONAY=1 AND DAGONAY=0 AND ENVANTER=0 AND IPTAL=0 AND BEKLEYENDURUM=1";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView onaysizhaligetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE DURUM=1 AND FABONAY=0 AND IPTAL=0 AND DAGONAY=0 AND ENVANTER=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView onaysizhaligetiryukari(DateTime buguntar)
        {
            string Sql = "SELECT *  FROM musteri WHERE TTARIH <=  " + "'" + buguntar + "'" +
                         "AND DURUM=1 AND FABONAY=0 AND IPTAL=0 AND DAGONAY=0 AND ENVANTER=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView bugunrafayerlesenler(DateTime buguntarM)
        {
            string Sql = "SELECT DISTINCT FISNO, RAFTARIH,SERVIS,RAFNO,HALIAD,M2,ISLEM,ADET,ADETB,FIYAT,TUTAR,RAFSAAT FROM FISISLE WHERE RAFTARIH =  " + "'" + buguntarM + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisisletakipgetir()
        {
            string Sql = "SELECT *  FROM FISISLETAKIP";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fabrikatakipgetir()
        {
            string Sql = "SELECT *  FROM TAKIP";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView musteritakipgetir()
        {
            string Sql = "SELECT *  FROM MUSTERITAKIP";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView giriscikisgetir()
        {
            string Sql = "SELECT *  FROM GIRISCIKIS";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView onaysizhaligetirikitarih(DateTime bastar, DateTime bittar)
        {

            string Sql = "SELECT *  FROM musteri WHERE (TARIH BETWEEN   " + "'" + bastar + "'" + " AND   " + "'" + bittar + "'" + ")" +
                         "AND DURUM=1 AND FABONAY=0 AND DAGONAY=0 AND ENVANTER=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView onaysizhaligetir1()
        {

            string Sql = "SELECT *  FROM musteri " +
                         "WHERE DURUM=1 AND FABONAY=1 AND DAGONAY=1 AND ENVANTER=1";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Hazirhaligetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE DURUM=1 AND FABONAY=1 AND IPTAL=0 AND ENVANTER=0 AND DAGONAY=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView GideceklerListesiGetir(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView arabayuklemegetirr(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM FISISLE " +
                "	WHERE ARABAYUKLEDUR=1 " +
                "   AND ARABADAGTAR =" + "'" + Tarih + "'";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb1(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "	AND ELTESDURUM=0 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb1Dagitilan(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "	AND ELTESDURUM=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb2(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Vakifozelgetir(string grupp, string halii)
        {
            string Sql = "  SELECT * " +
                "   FROM VAKIF " +
                "   WHERE ISADI =" + "'" + grupp + "'" +
                "   AND HALIAD =" + "'" + halii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb3(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb4(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirb5(DateTime Tarih, string serviis)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   AND SERVIS =" + "'" + serviis + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView baharGideceklerListesiGetir(string MUSNOOO, DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM BMUSTERI " +
                "	WHERE MUSTERINO=" + "'" + MUSNOOO + "'" +
                "	AND DAGITIM=1 " +
                "   AND DAGTARIH =" + "'" + Tarih + "'" +
                "   ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView baharrandevuGetir(string MUSNOOO, DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM BMUSTERI " +
                "	WHERE MUSTERINO=" + "'" + MUSNOOO + "'" +
                "	AND ACIL=1 " +
                "   AND ACILTARIH =" + "'" + Tarih + "'" +
                "   ORDER BY ID";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView paGideceklerListesiGetir(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE LISTEDUR=1 " +
                "   AND LISTETAR =" + "'" + Tarih + "'" +
                "   AND LISTEDURA= 0)" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView cikanservisgetir(DateTime Tarih)
        {
            string Sql = "SELECT * FROM CIKANSERVIS WHERE TARIH= " + "'"
                            + Tarih + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView hazironaytarihgetirr(DateTime Tarih)
        {
            string Sql = "SELECT * FROM musteri WHERE HAZIRONAYTARIH= " + "'"
                            + Tarih + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gelentelefongetir(DateTime Tarih)
        {
            string Sql = "SELECT * FROM GELENTEL WHERE TARIH= " + "'"
                            + Tarih + "'" +
                            " ORDER BY ID DESC ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gelentelefongetircevapsiz(DateTime Tarih)
        {
            string Sql = "SELECT * FROM GELENTEL WHERE TARIH= " + "'"
                            + Tarih + "'" +
                            "AND CEVAP=0" +
                            " ORDER BY ID DESC ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView cikanservisgetirtoplama(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM CIKANSERVIS" +
                "	WHERE DURUM=0 " +
                "   AND TARIH =" + "'" + Tarih + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView cikanservisgetirDagitim(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM CIKANSERVIS" +
                "	WHERE DURUM=1 " +
                "   AND TARIH =" + "'" + Tarih + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirkalanlar(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ELTESDURUM=0" +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView GideceklerListesiGetirteslimedilenler(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ELTESDURUM=1" +
                "   AND DAGTAR =" + "'" + Tarih + "'" +
                "   ORDER BY SRIRA ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sonGideceklerListesiGetir(DateTime Tarih)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ESONONAY=0 " +
                "   AND DAGTAR =" + "'" + Tarih + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView onaysizenvantergetir()
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ENVANTER=0 ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sononaysizenvantergetir()
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ESONONAY=0 ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bizfiyatgetir()
        {
            string Sql = "  SELECT * " +
                "   FROM HALFIY" +
                "	WHERE E=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ANTifiyatgetir()
        {
            string Sql = "  SELECT * FROM ANTIFIYAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Esnaffiyatgetir(int Efiy)
        {
            string Sql = "SELECT * FROM HALFIY WHERE E = " + "'"
                             + Efiy + "'" +
                             " AND EM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView bhalifiyatgetir(string musnoo)
        {
            string Sql = "SELECT * FROM BHALIFIYAT WHERE MUSTERINO = " + "'"
                             + musnoo + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView comboaltkatyukle(string kate)
        {
            string Sql = "SELECT * FROM KASAALTKAT WHERE KATEGORI = " + "'"
                             + kate + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView comboaltkatyukleatipi(string kate)
        {
            string Sql = "SELECT * FROM KASAALTKATATIP WHERE KATEGORI = " + "'"
                             + kate + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gidercomboaltkatyukle(string kate)
        {
            string Sql = "SELECT * FROM GIDERALTKAT WHERE KATEGORI = " + "'"
                             + kate + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gidercomboaltkatyukleatipi(string kate)
        {
            string Sql = "SELECT * FROM GIDERALTKATATIP WHERE KATEGORI = " + "'"
                             + kate + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView combopersonelyukle()
        {
            string Sql = "SELECT * FROM PERSONEL";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView indirimorangetir()
        {
            string Sql = "SELECT * FROM INDIRIM";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView makbuznoara(string mno)
        {
            string Sql = "SELECT * FROM TAHSILAT WHERE MAKBUZ = " + "'"
                             + mno + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView talsiltarara(int idd, DateTime tarR)
        {
            string Sql = "SELECT * FROM TAHSILAT WHERE ESID = " + "'"
            + idd + "'" + " AND  TARIH = " + "'"
            + tarR + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fiyatbosgetir(int kfiy)
        {
            string Sql = "SELECT * FROM HALFIY WHERE E = " + "'"
                             + kfiy + "'" +
                             " AND EM=11111111";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView yyikamafiyatgetir()
        {
            string Sql = "SELECT * FROM YYIKAMAFIYAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Esnafmusterifiyat(int fiy)
        {
            string Sql = "SELECT * FROM HALFIY WHERE EM = " + "'"
                           + fiy + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView IslemleriGetir()
        {
            string Sql = "SELECT * FROM personel";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView IslemleriGetir11()
        {
            string Sql = "SELECT * FROM personel WHERE SOFOR=1";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView RAFSAYIGETIRR()
        {
            string Sql = "SELECT * FROM RAFSAYI";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView resopGetir()
        {
            string Sql = "SELECT * FROM ISLEM";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fiyattabloGetir()
        {
            string Sql = "SELECT * FROM FIYATTABLO";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fiyattabloGetirpathwokr()
        {
            string Sql = "SELECT * FROM FIYATTA";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView personelGetir()
        {
            string Sql = "SELECT * FROM YOKLAMA";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView raporGetir()
        {
            string Sql = "SELECT * FROM FISISLE";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView tekrapor(DateTime tar)
        {
            string Sql = "SELECT * FROM FISISLE WHERE YTARIH =  " + "'" + tar + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView olcumm2getir(DateTime tar)
        {
            string Sql = "SELECT * FROM OLCUMM2 WHERE TARIH =  " + "'" + tar + "' ORDER BY ID DESC";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ararapor(int idd)
        {
            string Sql = "SELECT * FROM FISISLE WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView rafbulb1(int idd)
        {
            string Sql = "SELECT * FROM RAFB1 WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView rafbulb2(int idd)
        {
            string Sql = "SELECT * FROM RAFB2 WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView rafbulb3(int idd)
        {
            string Sql = "SELECT * FROM RAFB3 WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView rafbulb4(int idd)
        {
            string Sql = "SELECT * FROM RAFB4 WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView rafbulDEPO(int idd)
        {
            string Sql = "SELECT * FROM RAFDEPO WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public void rafduzenleb1(int IDD)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB1", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@SERVIS"].Value = "";
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = 0;
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void arabayuklehazirla1(int IDD, int ARABAYUK, DateTime ERRRR)
        {
            OleDbCommand Komut = new OleDbCommand("ARABAYUKLEHAZIRLA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ARABAYUKLEDUR", OleDbType.Integer);
            Komut.Parameters.Add("@ARABADAGTAR", OleDbType.Date);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@ARABAYUKLEDUR"].Value = ARABAYUK;
            Komut.Parameters["@ARABADAGTAR"].Value = ERRRR;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void arabayuklehazirlaONAY(int IDD, int ARABAYUK, DateTime ERRRR, string YUKLEYEN, string SAAT)
        {
            OleDbCommand Komut = new OleDbCommand("ARABAYUKLEHAZIRLAONAY", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@AYUKLEDUR", OleDbType.Integer);
            Komut.Parameters.Add("@AYUKLETARIH", OleDbType.Date);
            Komut.Parameters.Add("@AYUKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@AYUKLESAAT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@AYUKLEDUR"].Value = ARABAYUK;
            Komut.Parameters["@AYUKLETARIH"].Value = ERRRR;
            Komut.Parameters["@AYUKLEYEN"].Value = YUKLEYEN;
            Komut.Parameters["@AYUKLESAAT"].Value = SAAT;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void rafduzenleb2(int IDD)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB2", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@SERVIS"].Value = "";
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = 0;
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void rafduzenleb3(int IDD)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB3", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@SERVIS"].Value = "";
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = 0;
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void rafduzenleb4(int IDD)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEB4", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@SERVIS"].Value = "";
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = 0;
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void rafduzenleDEPO(int IDD)
        {
            OleDbCommand Komut = new OleDbCommand("RAFDUZENLEDEPO", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@BARKODNO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIADET", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@SERVIS"].Value = "";
            Komut.Parameters["@MUSTERINO"].Value = "";
            Komut.Parameters["@BARKODNO"].Value = "";
            Komut.Parameters["@FISNO"].Value = "";
            Komut.Parameters["@SERI"].Value = "";
            Komut.Parameters["@DURUM"].Value = 0;
            Komut.Parameters["@HALIADET"].Value = "";

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public DataView araraporxx(int idd)
        {
            string Sql = "SELECT * FROM FISISLE WHERE ID =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView araraporxxADSOYAD(int idd)
        {
            string Sql = "SELECT ID,AD,SOYAD FROM musteri WHERE ID =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView araraporkkk(int idd)
        {
            string Sql = "SELECT * FROM FISISLE WHERE MUSTERINO =  " + "'" + idd + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikirapor(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (YTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ekadresm2getir(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM musteri WHERE (ADRESATAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                            "AND EKADRES=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ekadresm2getirantibak(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM musteri WHERE (ADRESATAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                            "AND ANTI=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraportoplayan(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (ALISTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraporyikayan(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (BARTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraporyikayanustabasi(DateTime Bastar, DateTime Bittar, string ustabasiii)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (BARTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                                                      "AND BARUSTABASI=" + "'" + ustabasiii + "'";
            //string Sql = "SELECT * FROM FISISLE WHERE BARTARIH=" + "'" + tarihhh + "'" +
            //           "AND BARUSTABASI=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitareksikm2(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (ALISTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                                                        "AND TAKIPDURUMU=0 ORDER BY FISNO, ADETB ASC ";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitareksikm2paketleme(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (ALISTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                                                        "AND RAFDURUM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraporpaketustabasi(DateTime Bastar, DateTime Bittar, string ustabasiii)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (PAKETTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                                                      "AND PAKETUSTABASI=" + "'" + ustabasiii + "'";
            //string Sql = "SELECT * FROM FISISLE WHERE BARTARIH=" + "'" + tarihhh + "'" +
            //           "AND BARUSTABASI=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraporyikayanPERSONEL(DateTime Bastar, DateTime Bittar, string personellll)
        {
            string Sql = "  SELECT * FROM YIKAMAPERSONEL WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                                                     "AND PERSONEL=" + "'" + personellll + "'";

            //  string Sql = "  SELECT * " +
            //    "   FROM YIKAYANPERSONEL WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
            //                     "AND PERSONEL=" + "'" + personellll + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiraporPAKELEYEN(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (PAKETTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView ikirapordagitim(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM FISISLE WHERE (DAGTAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisnoGideceklerListesiGetir(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO = " + "'"
                           + fisno + "'" +
                           " AND DAGONAY=1";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sonfisnoGideceklerListesiGetir(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO = " + "'"
                           + fisno + "'" +
                           " AND DAGONAY=1 AND ESONONAY=0 ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitarihGideceklerListesiGetir(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 " +
                "   AND  ( DAGTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitarihenvanter(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE ENVANTER=0 " +
                "   AND  ( DAGTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitarihenvanter11(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE ENVANTER=0 " +
                "   AND DAGONAY=1" +
                "   AND  ( DAGTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitarihenvanterkale(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1" +
                "   AND  ( ENVANTERTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sonikitarihenvanter(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE DAGONAY=1 AND ESONONAY=0 " +
                "   AND  ( DAGTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikiserienvanter(string seri, string seria, string serib)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE SERI = " + "'" + seri + "'" + " AND ENVANTER=0 " +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView atipiikiseri(string seri, string seria, string serib, string musterino)
        {
            string Sql = "  SELECT * " +
                "   FROM AMUSTERI " +
                "	WHERE SERI = " + "'" + seri + "'" + " AND MUSTERINO = " + "'" + musterino + "'" +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView checkikiserienvanter(string seri, string seria, string serib)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE SERI = " + "'" + seri + "'" + " AND ENVANTER=0 " +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sonikiserienvanter(string seri, string seria, string serib)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE SERI = " + "'" + seri + "'" + " AND ESONONAY=0 " +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gaziikiseri(string seri, string seria, string serib)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE SERI = " + "'" + seri + "'" +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView gaziikiserionay(string seri, string seria, string serib)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri " +
                "	WHERE SERI = " + "'" + seri + "'" + " AND FABONAY=0 " +
                "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView MahallesemtGetir()
        {
            string Sql = "SELECT * FROM MAHALLE";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Esnafgetir()
        {
            string Sql = "SELECT * FROM ESNAFL";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView smsayargetirhepsi()
        {
            string Sql = "SELECT ID,SMS,SMSMETIN1,SMSMETIN2,SMSBASLIK,BARCODE,BARCODEFIRMA,BARCODETEL FROM AYAR";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView smsayargetir()
        {
            string Sql = "SELECT ID,SMS,SMSMETIN1,SMSMETIN2,SMSBASLIK FROM AYAR";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView barcodeayargetir()
        {
            string Sql = "SELECT ID,BARCODE,BARCODEFIRMA,BARCODETEL FROM AYAR";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView AEsnafgetir()
        {
            string Sql = "SELECT * FROM AESNAF";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BEsnafgetir()
        {
            string Sql = "SELECT * FROM BESNAF";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ilkEsnafgetir()
        {
            string Sql = "SELECT * FROM ESNAFL";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasakatcombogetir()
        {
            string Sql = "SELECT * FROM KASAKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasakatcombogetiratipi()
        {
            string Sql = "SELECT * FROM KASAKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView Giderkatcombogetir()
        {
            string Sql = "SELECT * FROM GIDERKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Giderkatcombogetiratipi()
        {
            string Sql = "SELECT * FROM GIDERKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView pazarlamakatyukle()
        {
            string Sql = "SELECT * FROM PAZARLAMAKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView servisackapagetir()
        {
            string Sql = "SELECT * FROM SERVISC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView OTOERGUNYUKLE()
        {
            string Sql = "SELECT * FROM ERHAN";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView AHaligetir(int idda)
        {
            string Sql = "SELECT * FROM AHALI WHERE AID=" + "'" + idda + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView AHalifigetir(int idda)
        {
            string Sql = "SELECT * FROM AHALI WHERE ID=" + "'" + idda + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView yikamapersonelgetir(DateTime tarihh)
        {
            //string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH=" + "'" + tarihh + "'";
            string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH= " + "'"
                  + tarihh + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView paketpersonelgetir(DateTime tarihh)
        {
            //string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH=" + "'" + tarihh + "'";
            string Sql = "SELECT * FROM PAKETLEMEPERSONEL WHERE TARIH= " + "'"
                  + tarihh + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView toplayanpersonelgetir(DateTime tarihh)
        {
            //string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH=" + "'" + tarihh + "'";
            string Sql = "SELECT * FROM TOPLAYANPERSONEL WHERE TARIH= " + "'"
                  + tarihh + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView yikamapersonelgetirDistin(DateTime tarihh)
        {

            string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH= " + "'"
                  + tarihh + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }

        public DataView paketlemepersonelgetirDistin(DateTime tarihh)
        {

            string Sql = "SELECT * FROM PAKETLEMEPERSONEL WHERE TARIH= " + "'"
                  + tarihh + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView Tahsilathepsinigetir()
        {
            string Sql = "SELECT * FROM TAHSILAT ORDER BY TARIH desc";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView pazargirisgetir()
        {
            string Sql = "SELECT * FROM PAZARLAMA ORDER BY ID desc";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView halifiyatdoldur()
        {
            string Sql = "SELECT * FROM HALFIY";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Tahsilatbosgetir()
        {
            string Sql = "SELECT * FROM TAHSILAT WHERE ID=9999999999";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterifisgetir(string iddd, DateTime tarihhh)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND TARIH=" + "'" + tarihhh + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterikitarihgelen(DateTime Bastar, DateTime Bittar, string iddd)
        {
            string Sql = "  SELECT * " +
                "   FROM AFISISLE WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                     " AND MUSTERINO=" + "'" + iddd + "'";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView bmusterifisgetir(string iddd, DateTime tarihhh, string fisnoo, string seriii)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND TARIH=" + "'" + tarihhh + "'" +
                         "AND FISNO=" + "'" + fisnoo + "'" +
                         "AND SERI=" + "'" + seriii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView yikamabilgigetir(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE BARTARIH=" + "'" + tarihhh + "'" +
                         "AND BARUSTABASI=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView paketbilgigetirRRRRR(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE PAKETTARIH=" + "'" + tarihhh + "'" +
                         "AND PAKETUSTABASI=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ToplayanbilgigetirRRRRRiki(DateTime tarih1, DateTime tarih2, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE (ALISTARIH BETWEEN   " + "'" + tarih1 + "'" + " AND   " + "'" + tarih2 + "'" + ")" +
                         "AND ASOFOR=" + "'" + ustabasii + "'";



            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ToplayanbilgigetirRRRRR(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE ALISTARIH=" + "'" + tarihhh + "'" +
                         "AND ASOFOR=" + "'" + ustabasii + "'";



            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView pabilgigetirRRRRR(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM MUSTERI WHERE ALISTARIH=" + "'" + tarihhh + "'" +
                         "AND ASOFOR=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }


        public DataView dagitanbilgigetirRRRRR(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * " +
                         "FROM FISISLE " +
                        "WHERE DAGTAR=" + "'" + tarihhh + "'" +
                        "AND TSOFOR=" + "'" + ustabasii + "'" +
                         "AND ((ENVANISLE IN('PARASI ALINDI','POS')) OR (E <> '0' AND ENVANISLE='ALINMADI')) ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }


        public DataView dagitanbilgigetirRRRRRiki(DateTime tarih11, DateTime tarih22, string ustabasii)
        {
            string Sql = "SELECT * " +
                         "FROM FISISLE " +
                         "WHERE (DAGTAR BETWEEN   " + "'" + tarih11 + "'" + " AND   " + "'" + tarih22 + "'" + ")" +
                         "AND TSOFOR=" + "'" + ustabasii + "'" +
                         "AND ((ENVANISLE IN('PARASI ALINDI','POS')) OR (E <> '0' AND ENVANISLE='ALINMADI')) ";

            //   "AND (E != '0' AND ENVANISLE='ALINMADI')");
            //  "OR (CASE WHEN (E !=0) THEN ENVANISLE IN('ALINMADI') END)";
            //  (CASE WHEN (H.Alacak != 0) THEN H.Alacak=H.Alacak-SH.KdvTutar ELSE H.Alacak=H.Alacak END)
            /*
            string Sql = "  SELECT * " +
              "   FROM musteri " +
              "	WHERE SERI = " + "'" + seri + "'" + " AND FABONAY=0 " +
              "   AND  ( FISNO BETWEEN  " + "'" + seria + "'" + " AND   " + "'" + serib + "'" + ")";
             * 
             string Sql = "SELECT * FROM FISISLE WHERE DAGTAR=" + "'" + tarihhAFh + "'" +
                         "AND TSOFOR=" + "'" + ustabasii + "'" +                    
                         "AND ENVANISLE IN('PARASI ALINDI','POS')" +
                         "AND OR(E != '0' AND ENVANISLE='ALINMADI')";

            */
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }

        public DataView dagitanbilgigetirRRRRRESKİİ(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE DAGTAR=" + "'" + tarihhh + "'" +
                         "AND TSOFOR=" + "'" + ustabasii + "'" +
                          "AND ENVANISLE IN('PARASI ALINDI','POS')";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView yikamabilgigetirpersonel(DateTime tarihhhj, string ustabasiij)
        {
            string Sql = "SELECT * FROM YIKAMAPERSONEL WHERE TARIH=" + "'" + tarihhhj + "'" +
                         "AND USTABASI=" + "'" + ustabasiij + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView paketbilgigetirpersonel(DateTime tarihhhj, string ustabasiij)
        {
            string Sql = "SELECT * FROM PAKETLEMEPERSONEL WHERE TARIH=" + "'" + tarihhhj + "'" +
                         "AND USTABASI=" + "'" + ustabasiij + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView toplayanbilgigetirpersonel(DateTime tarihhhj, string ustabasiij)
        {
            string Sql = "SELECT * FROM TOPLAYANPERSONEL WHERE TARIH=" + "'" + tarihhhj + "'" +
                         "AND USTABASI=" + "'" + ustabasiij + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView toplayanbilgigetirpersonelrapor(DateTime Bastar, DateTime Bittar, string ustabasiijk)
        {
            string Sql = "SELECT * FROM TOPLAYANPERSONEL WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                         "AND PERSONEL=" + "'" + ustabasiijk + "'";

            // string Sql = "  SELECT * " +
            //     "   FROM KASAGELEN WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
            //          " AND DURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView PAKETbilgigetir(DateTime tarihhh, string ustabasii)
        {
            string Sql = "SELECT * FROM FISISLE WHERE PAKETTARIH=" + "'" + tarihhh + "'" +
                         "AND PAKETUSTABASI=" + "'" + ustabasii + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterifisnogetir(string iddd, string fisnoo)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND FISNO=" + "'" + fisnoo + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bmusterifisnogetir(string iddd, string fisnoo)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND FISNO=" + "'" + fisnoo + "'" +
                         "AND DAGITIM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bmusterifisnogetiraa(string iddd, string fisnoo)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND FISNO=" + "'" + fisnoo + "'";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bhazirhalilarigetir(string iddd)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND DURUM=1 AND DAGITIM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bhazirhalilarolmayanlar(string iddd)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND DURUM=0 AND DAGITIM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BTUMmusterifisnogetir(string iddd)
        {
            string Sql = "SELECT * FROM BMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterionaysiz(string iddd)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND DURUM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterionayli(string iddd)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amustegonderilmis(string iddd)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND GONDER=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amustegonderilmismemis(string iddd)
        {
            string Sql = "SELECT * FROM AMUSTERI WHERE MUSTERINO=" + "'" + iddd + "'" +
                         "AND GONDER=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterifiyatgetir(string iddd, string ADDD)
        {
            string Sql = "SELECT * FROM AHALI WHERE AID=" + "'" + iddd + "'" +
                         "AND AD=" + "'" + ADDD + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusterifiyatbosgetir()
        {
            string Sql = "SELECT * FROM AHALI WHERE AID=" + "'" + 1111 + "'" +
                         "AND AD=" + "'" + 11111 + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView amusteritumfisgetir(string iddd)
        {
            string Sql = "SELECT * FROM AFISISLE WHERE MUSTERINO=" + iddd;

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView MusteriGetir(DateTime islentar)
        {
            string Sql = "SELECT * FROM musteri WHERE ISLENTAR =  " + "'" + islentar + "'" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView EsnafHesapGetir(int efnafid)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +
                         "AND ESNAFIDM=0 AND FABONAY=1 AND DAGONAY=1 AND ESNAFC=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView odemelistegetircombo(int efnafid)
        {
            string Sql = "SELECT * FROM ODEME WHERE KATID =  " + "'" + efnafid + "'" +
                         "ORDER BY TARIH ASC";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView EsnafHesapGetirKKK(int efnafid)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +
                         "AND ESNAFIDM=0 AND FABONAY=1 AND DAGONAY=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView EsnafHesapGetirikitarihhh(int efnafid, DateTime Bastar, DateTime Bittar)
        {
            string Sql = "SELECT * FROM musteri WHERE (DAGTAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                        "AND ESNAFID =  " + "'" + efnafid + "'" +
                        "AND ESNAFIDM=0 AND FABONAY=1 AND DAGONAY=1";
            //"   FROM KASAGELEN WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
            // "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Esnafteslimolmayanlargetir(int efnafid)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +
                         "AND DAGONAY=0 AND ESNAFC=0 AND IPTAL=0 AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView EsnafHesapGetirkapatilanlar(int efnafid)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +
                         "AND ESNAFIDM=0 AND FABONAY=1 AND DAGONAY=1 AND ESNAFC=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView geriEsnafHesapGetir(int efnafid)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafid + "'" +
                         "AND ESNAFIDM=0 AND FABONAY=1 AND DAGONAY=1 AND ENVANTER=0 AND ESNAFC=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView mahallelistele()
        {
            string Sql = "SELECT * FROM MAHALLE";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView checkedilmemisler()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND ENVANTERDURUM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagelenlistele(DateTime tarihh)
        {
            string Sql = "SELECT * FROM KASAGELEN WHERE TARIH =  " + "'" + tarihh + "'" +
                         "AND DURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ODEMElistele(DateTime tarihh)
        {
            string Sql = "SELECT * FROM ODEME WHERE TARIH =  " + "'" + tarihh + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ODEMElisteleayyil(DateTime tarihh)
        {
            string Sql = "SELECT * FROM ODEME WHERE month(TARIH) AND year(TARIH)";
            // "select * from tablo_adı where month(tarih_tutan_alan_adı) = 8 and year(tarih_tutan_alan_adı)=2008"

            // SELECT datename(month,getdate())+' '+datename(year,getdate())
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView odemelisteikitarih(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT *  FROM ODEME WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                         "ORDER BY TARIH ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView odemetumliste()
        {
            string Sql = "SELECT *  FROM ODEME";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagelenlisteleatipi(DateTime tarihh)
        {
            string Sql = "SELECT * FROM KASAGELENATIP WHERE TARIH =  " + "'" + tarihh + "'" +
                         "AND DURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagelenlisteleikitar(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM KASAGELEN WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                     " AND DURUM=0";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagelenlisteleikitaratipi(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM KASAGELENATIP WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                     " AND DURUM=0";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView kasagidenlisteleikitar(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM KASAGELEN WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                 " AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagidenlisteleikitaratipi(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM KASAGELENATIP WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                 " AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagidenlistele(DateTime tarihh)
        {
            string Sql = "SELECT * FROM KASAGELEN WHERE TARIH =  " + "'" + tarihh + "'" +
                         "AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasagidenlisteleatipi(DateTime tarihh)
        {
            string Sql = "SELECT * FROM KASAGELENATIP WHERE TARIH =  " + "'" + tarihh + "'" +
                         "AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView checkedilmemisleriptallerharic()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND ENVANTERDURUM=0 AND IPTAL=0 AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView envanterhazir()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView envanterhazir11()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND DURUM=1 AND IPTAL=0 AND FABONAY=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView envanterhaziriptaller()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND DURUM=1 AND IPTAL=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView checkedilmisler()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANTER =0" +
                         "AND ENVANTERDURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView checkenvanterfisno(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO =  " + "'" + fisno + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisnoyagoreara(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO =  " + "'" + fisno + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisnoyagoreara2(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO =  " + "'" + fisno + "'" +
                         " ORDER BY ID ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisnoyagoreara2tek(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO =  " + "'" + fisno + "'" +

                         "AND ENVANTER= 0 " +
                         " ORDER BY ID ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView fisnoyagoreara2tekDAGTAR(string fisno)
        {
            string Sql = "SELECT * FROM musteri WHERE FISNO =  " + "'" + fisno + "'" +
                         "AND DAGONAY= 1 " +
                         "AND ENVANTER= 0 ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView esnafara(string esnafno)
        {
            string Sql = "SELECT * FROM ESNAFL WHERE ESNAF LIKE'" + esnafno + "%'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ideyegoreara(string iddd)
        {
            string Sql = "SELECT * FROM musteri WHERE ID =  " + "'" + iddd + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView TahsilatGetir(int tahsil)
        {
            string Sql = "SELECT * FROM TAHSILAT WHERE ESID =  " + "'" + tahsil + "'" +
                         "AND DURUM=0 ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView TahsilatGetirKKKK(int tahsil)
        {
            string Sql = "SELECT * FROM TAHSILAT WHERE ESID =  " + "'" + tahsil + "'" +
                         "AND DURUM=0 ";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView MusteriHesapGetir(int efnafidm)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafidm + "'" +
                         "AND ESNAFIDM=" + "'" + efnafidm + "'" +
                         "AND FABONAY=1 AND DAGONAY=1 AND ESNAFC=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView MusteriHesapGetirkapanmayan(int efnafidm)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafidm + "'" +
                         "AND ESNAFIDM=" + "'" + efnafidm + "'" +
                         "AND ESNAFCKAPA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView MusteriHesapGetirkapanmayanCCC(int efnafidm)
        {
            string Sql = "SELECT * FROM musteri WHERE ESNAFID =  " + "'" + efnafidm + "'" +
                         "AND ESNAFIDM=" + "'" + efnafidm + "'";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }


        public DataView adresbul(string adres)
        {
            string Sql = "SELECT * FROM musteri WHERE  ADRES  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + adres + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telbulev(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  TEL1  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telbulevtek(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  TEL1  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'" +
                "AND ENVANTER= 0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView adagoreara(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  AD  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView adagorearatek(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  AD  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'" +
                "AND ENVANTER= 0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView soyadagoreara(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  SOYAD  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView soyadagorearatek(string telac)
        {
            string Sql = "SELECT * FROM musteri WHERE  SOYAD  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telac + "'" + "+" + "'" + "%" + "'" +
                "AND ENVANTER= 0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telbuleCEP(DateTime bastarih, DateTime sontarihh, string telacer)
        {
            string Sql = "SELECT * FROM musteri WHERE  (TARIH BETWEEN   " + "'" + bastarih + "'" + " AND   " + "'" + sontarihh + "'" + ")" +
            " AND CEP  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telacer + "'" + "+" + "'" + "%" + "'" +
                " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public void ucretsizguncelle(int ID, int durumm)
        {
            OleDbCommand Komut = new OleDbCommand("UCRETSIZGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETSIZ", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@UCRETSIZ"].Value = durumm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void envantersoforekle(int ID, string sofor, string mavin, DateTime dagtar, string envanislem)
        {
            OleDbCommand Komut = new OleDbCommand("ENVANTERSOFORA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TSOFOR", OleDbType.Char);
            Komut.Parameters.Add("@TMAVIN", OleDbType.Char);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@ENVANISLE", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TSOFOR"].Value = sofor;
            Komut.Parameters["@TMAVIN"].Value = mavin;
            Komut.Parameters["@DAGTAR"].Value = dagtar;
            Komut.Parameters["@ENVANISLE"].Value = envanislem;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void TEKRARekle(int ID, int TEKRARR)
        {
            OleDbCommand Komut = new OleDbCommand("TEKRAREKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TEKRAR"].Value = TEKRARR;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void UCRETSİZekle(int ID, int UCRETSIZZ)
        {
            OleDbCommand Komut = new OleDbCommand("UCRETSIZEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETSIZ", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@UCRETSIZ"].Value = UCRETSIZZ;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kirkimduzenle(int ID, string patkirkan, DateTime kirtar, string kirekleyen)
        {
            OleDbCommand Komut = new OleDbCommand("KIRKIMERGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@PATCHKIRKAN", OleDbType.Char);
            Komut.Parameters.Add("@PATCHKIRKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@PATCHEKLEYEN", OleDbType.Char);


            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@PATCHKIRKAN"].Value = patkirkan;
            Komut.Parameters["@PATCHKIRKTARIH"].Value = kirtar;
            Komut.Parameters["@PATCHEKLEYEN"].Value = kirekleyen;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void PATDAgitim(int ID, int durumm, DateTime pattarih)
        {
            OleDbCommand Komut = new OleDbCommand("PATCHDAGITIM", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@PATCHTESLIMAT", OleDbType.Char);
            Komut.Parameters.Add("@PATCHTESLIMATTARIH", OleDbType.Date);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@PATCHTESLIMAT"].Value = durumm;
            Komut.Parameters["@PATCHTESLIMATTARIH"].Value = pattarih;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void tekrarguncelle(int ID, int durummB)
        {
            OleDbCommand Komut = new OleDbCommand("TEKRARGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@TEKRAR"].Value = durummB;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void halifiyatguncelle(int ID, int EE, int emm, string haliad, string islem, float fiyat, float afiyat, string esad)
        {
            OleDbCommand Komut = new OleDbCommand("HALIFIYATGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@E", OleDbType.Integer);
            Komut.Parameters.Add("@EM", OleDbType.Integer);
            Komut.Parameters.Add("@HALIAD", OleDbType.VarChar);
            Komut.Parameters.Add("@ISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Single);
            Komut.Parameters.Add("@ESAD", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@E"].Value = EE;
            Komut.Parameters["@EM"].Value = emm;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islem;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@AFIYAT"].Value = afiyat;
            Komut.Parameters["@ESAD"].Value = esad;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void esnafguncelle(int ID, string esnaff, string kodd, string tell, string cepp, string adress, string semmt, int semtsira, string mahallead, int mahallesira, string servis, string add, string paraola, int esdurum, int paradurum, int sorun)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFGUNCELLE22", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAF", OleDbType.Char);
            Komut.Parameters.Add("@KOD", OleDbType.Char);
            Komut.Parameters.Add("@TEL", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@SEMT", OleDbType.VarChar);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAH", OleDbType.VarChar);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.VarChar);
            Komut.Parameters.Add("@PAROLA", OleDbType.VarChar);
            Komut.Parameters.Add("@ESDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@PARADURUM", OleDbType.Integer);
            Komut.Parameters.Add("@SORUN", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ESNAF"].Value = esnaff;
            Komut.Parameters["@KOD"].Value = kodd;
            Komut.Parameters["@TEL"].Value = tell;
            Komut.Parameters["@CEP"].Value = cepp;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@SEMT"].Value = semmt;
            Komut.Parameters["@SSIRA"].Value = semtsira;
            Komut.Parameters["@MAH"].Value = mahallead;
            Komut.Parameters["@MSIRA"].Value = mahallesira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@AD"].Value = add;
            Komut.Parameters["@PAROLA"].Value = paraola;
            Komut.Parameters["@ESDURUM"].Value = esdurum;
            Komut.Parameters["@PARADURUM"].Value = paradurum;
            Komut.Parameters["@SORUN"].Value = sorun;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void mahalleguncelle(int ID, string SEMTAAD, int semtsira, string mahallead, int mahallesira, string servis, string servis2, int siraiki, int siratek)
        {
            OleDbCommand Komut = new OleDbCommand("MAHALLEGUNCELLE22", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SEMTAD"].Value = SEMTAAD;
            Komut.Parameters["@SSIRA"].Value = semtsira;
            Komut.Parameters["@MAHAD"].Value = mahallead;
            Komut.Parameters["@MSIRA"].Value = mahallesira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@SSIRAIKI"].Value = siraiki;
            Komut.Parameters["@SSIRAUC"].Value = siratek;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void denemekguncelle(int ID, string SOFOR, string mavin)
        {
            OleDbCommand Komut = new OleDbCommand("TDENEGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ASOFOR", OleDbType.Char);
            Komut.Parameters.Add("@AMAVIN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ASOFOR"].Value = SOFOR;
            Komut.Parameters["@AMAVIN"].Value = mavin;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void tutarkaydetguncelle(int ID, int oran, float orantut)
        {
            OleDbCommand Komut = new OleDbCommand("TUTARKAYDETGUN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@ORANTUTAR", OleDbType.Single);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@ISORAN"].Value = oran;
            Komut.Parameters["@ORANTUTAR"].Value = orantut;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public DataView telbuleTEL1(DateTime bastarih, DateTime sontarihh, string telacer)
        {
            string Sql = "SELECT * FROM musteri WHERE  (TARIH BETWEEN   " + "'" + bastarih + "'" + " AND   " + "'" + sontarihh + "'" + ")" +
            " AND TEL1 LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telacer + "'" + "+" + "'" + "%" + "'" +
                " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telbuleTEL2(string telacer2)
        {
            string Sql = "SELECT * FROM musteri WHERE  TEL2  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telacer2 + "'" + "+" + "'" + "%" + "'" +
                " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView telisbul(string telis)
        {
            string Sql = "SELECT * FROM musteri WHERE TEL2 LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telis + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telisbultek(string telis)
        {
            string Sql = "SELECT * FROM musteri WHERE TEL2 LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
                + telis + "'" + "+" + "'" + "%" + "'" +
                 "AND ENVANTER =0 ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telcepbul(string cep)
        {
            string Sql = "SELECT * FROM musteri WHERE CEP LIKE" + "+" + "'" + "%" + "'" + "+" + "'"
                + cep + "'" + "+" + "'" + "%" + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView telcepbultek(string cep)
        {
            string Sql = "SELECT * FROM musteri WHERE CEP LIKE" + "+" + "'" + "%" + "'" + "+" + "'"
                + cep + "'" + "+" + "'" + "%" + "'" +
                "AND ENVANTER =0 ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView Bugunliste(DateTime buguntar)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistekamil(DateTime buguntar, string SERRR)
        {

            DateTime kar;
            kar = buguntar.AddDays(-3);
            string Sql = " SELECT * FROM musteri WHERE (SERVIS =  " + "'" + SERRR + "'" +
                       " AND  TARIH <=  " + "'" + buguntar + "'" +
                       //   "AND  (TARIH BETWEEN   " + "'" + kar + "'" + " AND   " + "'" + buguntar + "'" + ")"  +  
                       " AND  DURUM = 0" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(TARIH =  " + "'" + buguntar + "'" +
                       " AND SERVIS =  " + "'" + SERRR + "'" +
                       " AND  DURUM = 1" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(LISTETAR <=  " + "'" + buguntar + "'" +
                       " AND SERVIS =  " + "'" + SERRR + "'" +
                       " AND LISTEDUR=1" +
                       " AND LISTEDURA=0)" +
                       "OR(DAGTAR =  " + "'" + buguntar + "'" +
                       "AND SERVIS =  " + "'" + SERRR + "'" +
                       "AND DAGONAY=1" +
                       "AND ENVANTERDURUM=0)" +
                       "ORDER BY SRIRA ,MSIRA ASC";



            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistekamiltek(DateTime buguntar)
        {

            string Sql = " SELECT * FROM musteri WHERE (TARIH <=  " + "'" + buguntar + "'" +
                       // " AND  TARIH <=  " + "'" + buguntar + "'" +
                       " AND  DURUM = 0" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(TARIH =  " + "'" + buguntar + "'" +
                       // " AND SERVIS2 =  " + "'" + SERRR + "'" +
                       " AND  DURUM = 1" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(LISTETAR <=  " + "'" + buguntar + "'" +
                       // " AND SERVIS2 =  " + "'" + SERRR + "'" +
                       " AND LISTEDUR=1" +
                       " AND LISTEDURA=0)" +
                       "OR(DAGTAR =  " + "'" + buguntar + "'" +
                       // "AND SERVIS2 =  " + "'" + SERRR + "'" +
                       "AND DAGONAY=1" +
                       "AND ENVANTERDURUM=0)" +
                       "ORDER BY SSIRAUC ,MSIRA ASC";



            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistekamiliki(DateTime buguntar, string SERRR)
        {

            string Sql = " SELECT * FROM musteri WHERE (SERVIS2 =  " + "'" + SERRR + "'" +
                       " AND  TARIH <=  " + "'" + buguntar + "'" +
                       " AND  DURUM = 0" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(TARIH =  " + "'" + buguntar + "'" +
                       " AND SERVIS2 =  " + "'" + SERRR + "'" +
                       " AND  DURUM = 1" +
                       " AND  IPTAL = 0" +
                       " AND  ENVANTERDURUM = 0" +
                       " AND  ELTESDURUM = 0" +
                       " AND  DAGONAY = 0 )" +
                       " OR(LISTETAR <=  " + "'" + buguntar + "'" +
                       " AND SERVIS2 =  " + "'" + SERRR + "'" +
                       " AND LISTEDUR=1" +
                       " AND LISTEDURA=0)" +
                       "OR(DAGTAR =  " + "'" + buguntar + "'" +
                       "AND SERVIS2 =  " + "'" + SERRR + "'" +
                       "AND DAGONAY=1" +
                       "AND ENVANTERDURUM=0)" +
                       "ORDER BY SSIRAIKI ,MSIRA ASC";



            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView expertizlistele(DateTime buguntarG)
        {
            string Sql = "SELECT * FROM musteri WHERE EXPERTIZTARIH <=  " + "'" + buguntarG + "'" +
                         " AND EXPERTIZ=1" +
                         " AND EXSKAPAT=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }


        public DataView expertizlisteleikitarih(DateTime bastarih, DateTime sontarihh)
        {
            string Sql = "SELECT * FROM musteri WHERE (EXPERTIZTARIH BETWEEN   " + "'" + bastarih + "'" + " AND   " + "'" + sontarihh + "'" + ")" +
                         " AND EXPERTIZ=1" +
                         " AND EXSKAPAT=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }



        public DataView expertizlistelekapali(DateTime buguntarG)
        {
            string Sql = "SELECT * FROM musteri WHERE EXPERTIZTARIH <=  " + "'" + buguntarG + "'" +
                         " AND EXPERTIZ=1" +
                         " AND EXSKAPAT=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView odemesigelenliste(DateTime buguntar)
        {
            string Sql = "SELECT * FROM ODEME WHERE TARIH <=  " + "'" + buguntar + "'" +
                          " AND ODEME=0" +
                         " ORDER BY TARIH ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView YyikamaBugunliste(DateTime buguntar)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH =  " + "'" + buguntar + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                          " AND YERINDEYIKAMA=1" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb1(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb1toplanan(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH =  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=1" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb2(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb3(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb4(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteb5(DateTime buguntar, string serviss)
        {
            string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND SERVIS=" + "'" + serviss + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView acilhaligetir()
        {
            string Sql = "   SELECT * " +
                         "   FROM   musteri  " +
                         "   WHERE DURUM=1 AND FABONAY=0 AND IPTAL=0 AND DAGONAY=0 AND ENVANTER=0 AND ACIL=1";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView esnaflistele()
        {
            string Sql = "   SELECT * FROM ESNAFL ";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BMusteridagitimara(DateTime buguntar, string MUSNO)
        {
            // string Sql = "SELECT * FROM BMUSTERIDAGITIM WHERE TARIH =  " + "'" + buguntar + "' AND MUSTERINO" + "'" + MUSNO + "'";
            string Sql = "SELECT * FROM BMUSTERIDAGITIM WHERE TARIH=" + "'" + buguntar + "'" +
                         "AND MUSTERINO=" + "'" + MUSNO + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView Bugunlistedeneme(DateTime buguntar)
        {
            // string Sql = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + buguntar + "'" +
            //             " AND IPTAL=0" +
            //            " AND DURUM=0" +                         
            //            " ORDER BY ID DESC";
            /*
            string Sql = " SELECT * " +
                         " FROM   musteri  " +
                         " WHERE TARIH <=  " + "'" + buguntar + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=0" +                         
                         " ORDER BY ID DESC";
             * */
            //SELECT a.ID, a.AD,a.SOYAD FROM   MUSTERI a(nolock) WHERE a.TARIH>='10.09.2009' AND EXISTS(SELECT IDNO FROM OZELRAP(NOLOCK) WHERE  IDNO=a.ID AND TARIH<='08.08.2009')
            /*
              string Sql = "SELECT * " +
                        " FROM musteri " +
                        " WHERE TARIH <=  " + "'" + buguntar + "'" +
                         "AND IPTAL=0" +
                         "AND DURUM=0" +
                         "AND (SELECT ID OZELRAP WHERE TARIH <=  " + "'" + buguntar + "')";
            */
            string Sql = "SELECT * " +
                       " FROM musteri " +
                        " WHERE (TARIH <=  " + "'" + buguntar + "'" +
                        "AND IPTAL=0" +
                        "AND DURUM=0)" +
                        "OR(LISTETAR <=  " + "'" + buguntar + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0)" +
                        "OR(DAGTAR =  " + "'" + buguntar + "'" +
                        "AND DAGONAY=1)";

            /*
             *  string Sql = "SELECT * " +
                       " FROM musteri " +
                        " WHERE (TARIH <=  " + "'" + buguntar + "'" +
                        "AND IPTAL=0" +
                        "AND DURUM=0)" +
                        "OR(LISTETAR <=  " + "'" + buguntar + "'"+
                        "AND LISTEDUR=1"+
                        "AND LISTEDURA=0)";
             */
            /*
            string Sql = "  SELECT * " +
              "   FROM musteri " +
              "	WHERE DAGONAY=1 " +
              "   AND DAGTAR =" + "'" + Tarih + "'" +
              "   ORDER BY SRIRA ";    
            */

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab1(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR =  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab1alinan(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR =  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab2(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR <=  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab3(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR <=  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab4(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR <=  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kayitsizliste()
        {

            string Sql = "SELECT * FROM musteri WHERE DURUM =1 " +
                         "AND FABONAY=1" +
                         "AND ENVANTER=0" +
                         "AND DAGONAY=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlistedenemepab5(DateTime buguntar, string servissss)
        {

            string Sql = "SELECT * " +
                       " FROM musteri " +
                        "WHERE LISTETAR <=  " + "'" + buguntar + "'" +
                        "AND SERVIS=" + "'" + servissss + "'" +
                        "AND LISTEDUR=1" +
                        "AND LISTEDURA=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView palistegetir()
        {
            string Sql = "SELECT * FROM musteri WHERE ENVANISLEM =  " + "'ALINMADI'" +
                         " AND ESNAFID='0'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunlisteikitar(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                "   FROM musteri WHERE (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                 " AND IPTAL=0" +
                 " AND DURUM=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitarbugunalinan(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                 " FROM musteri WHERE (ADRESATAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                 " AND IPTAL=0" +
                 " AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView ikitariptalolan(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                 " FROM musteri WHERE (TTARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                 " AND IPTAL=1";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView yazdir(DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * " +
                " FROM musteri WHERE (ADRESATAR BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                " AND DURUM=1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugungirilen(DateTime girilentar)
        {
            string Sql = "SELECT * FROM musteri WHERE ISLENTAR =  " + "'" + girilentar + "'" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView toplayantekrapor(DateTime girilentar)
        {
            string Sql = "SELECT * FROM FISISLE WHERE ALISTARIH =  " + "'" + girilentar + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView yikayantekrapor(DateTime girilentar)
        {
            string Sql = "SELECT * FROM FISISLE WHERE BARTARIH =  " + "'" + girilentar + "'" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView PAKETLEYENtekrapor(DateTime girilentar)
        {
            string Sql = "SELECT * FROM FISISLE WHERE PAKETTARIH =  " + "'" + girilentar + "'" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView dagitantekrapor(DateTime girilentar)
        {
            string Sql = "SELECT * FROM FISISLE WHERE DAGTAR =  " + "'" + girilentar + "'" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView halistegel(DateTime haliistetar)
        {
            string Sql = "SELECT * FROM HALIISTE WHERE ISTARIH =  " + "'" + haliistetar + "'" +
                         " ORDER BY ID ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView vakifbarkodbul(int fisnooo)
        {
            string Sql = "SELECT * FROM VAKIF WHERE FISNO =  " + "'" + fisnooo + "'" +
                         " ORDER BY ID ASC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView vakifCENTIKbul()
        {
            string Sql = "SELECT * FROM VAKIF WHERE CENTIK = 1";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView centiksiztelbul(DateTime haliistetar, string TELEFONN)
        {
            string Sql = "SELECT * FROM GELENTEL WHERE TARIH =  " + "'" + haliistetar + "'" +
                         "AND TEL=" + "'" + TELEFONN + "'" +
                         "AND CEVAP=0";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;

        }
        public DataView Bugunalinen(DateTime alinantar)
        {
            string Sql = "SELECT * FROM musteri WHERE ADRESATAR =  " + "'" + alinantar + "'" +
                         " AND IPTAL=0" +
                         " AND DURUM=1" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Bugunalinendeneme(DateTime alinantar)
        {
            string Sql = "SELECT * FROM musteri WHERE ADRESATAR =  " + "'" + alinantar + "'" + "";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView topdagpa(DateTime alinantar)
        {
            // string Sql = "SELECT * FROM musteri WHERE ADRESATAR =  " + "'" + alinantar + "'" +
            //            " AND IPTAL=0" +
            //          " AND DURUM=1";
            //        "AND TSOFOR=" + "'" + ustabasii + "'" +
            //   string Sql2 = "SELECT * FROM musteri WHERE TARIH <=  " + "'" + alinantar + "'" +
            //               " AND IPTAL=0" +
            //             " AND DURUM=0";                         

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView iptalolanlar(DateTime iptaltar)
        {
            string Sql = "SELECT * FROM musteri WHERE TTARIH =  " + "'" + iptaltar + "'" +
                         " AND IPTAL=1" +
                         " ORDER BY ID DESC";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Esnafbigigetir(int id)
        {
            string Sql = "SELECT * FROM ESNAFL WHERE ID =  " + "'" + id + "'";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public void hazirmidegilmi(int musnoooo)
        {
            OleDbCommand Komut = new OleDbCommand("GIRISHAZIRA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FABONAY", OleDbType.Integer);
            Komut.Parameters.Add("@DAGONAY", OleDbType.Integer);
            Komut.Parameters.Add("@ID", OleDbType.Integer);

            Komut.Parameters["@FABONAY"].Direction = ParameterDirection.Output;
            Komut.Parameters["@DAGONAY"].Direction = ParameterDirection.Output;
            Komut.Parameters["@ID"].Direction = ParameterDirection.Input;
            Komut.Parameters["@ID"].Value = musnoooo;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();

            ListeK = new ArrayList();
            ListeK.Add(Komut.Parameters["@FABONAY"].Value.ToString());
            ListeK.Add(Komut.Parameters["@DAGONAY"].Value.ToString());

            Komut.Connection.Close();
        }
        public void GirisIdAl(string Adi, string Parola)
        {
            OleDbCommand Komut = new OleDbCommand("GIRISABCDE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@NO", OleDbType.Integer);
            Komut.Parameters.Add("@YETKI", OleDbType.Integer);
            Komut.Parameters.Add("@KASAYETKI", OleDbType.Integer);
            Komut.Parameters.Add("@UZAKKASA", OleDbType.Integer);
            Komut.Parameters.Add("@CC", OleDbType.Integer);
            Komut.Parameters.Add("@ANAEKRANYETKI", OleDbType.Integer);
            Komut.Parameters.Add("@AD", OleDbType.VarChar, 50);
            Komut.Parameters.Add("@PAROLA", OleDbType.VarChar, 10);

            Komut.Parameters["@NO"].Direction = ParameterDirection.Output;
            Komut.Parameters["@YETKI"].Direction = ParameterDirection.Output;
            Komut.Parameters["@KASAYETKI"].Direction = ParameterDirection.Output;
            Komut.Parameters["@UZAKKASA"].Direction = ParameterDirection.Output;
            Komut.Parameters["@CC"].Direction = ParameterDirection.Output;
            Komut.Parameters["@ANAEKRANYETKI"].Direction = ParameterDirection.Output;
            Komut.Parameters["@AD"].Direction = ParameterDirection.Input;
            Komut.Parameters["@PAROLA"].Direction = ParameterDirection.Input;

            Komut.Parameters["@AD"].Value = Adi;
            Komut.Parameters["@PAROLA"].Value = Parola;
            Komut.Connection.Open();
            Komut.ExecuteNonQuery();

            Liste = new ArrayList();
            Liste.Add(Komut.Parameters["@NO"].Value.ToString());
            Liste.Add(Komut.Parameters["@YETKI"].Value.ToString());
            Liste.Add(Komut.Parameters["@AD"].Value.ToString());
            Liste.Add(Komut.Parameters["@KASAYETKI"].Value.ToString());
            Liste.Add(Komut.Parameters["@UZAKKASA"].Value.ToString());
            Liste.Add(Komut.Parameters["@CC"].Value.ToString());
            Liste.Add(Komut.Parameters["@ANAEKRANYETKI"].Value.ToString());

            Komut.Connection.Close();
        }

        public void GirisIdAlESNAFB(string Adi, string Parola)
        {
            OleDbCommand Komut = new OleDbCommand("GIRISESNAFB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@YETKI", OleDbType.Integer);
            Komut.Parameters.Add("@IDNO", OleDbType.Integer);
            // Komut.Parameters.Add("@FIRMA", OleDbType.VarChar);
            Komut.Parameters.Add("@AD", OleDbType.VarChar, 50);
            Komut.Parameters.Add("@PAROLA", OleDbType.VarChar, 10);

            Komut.Parameters["@YETKI"].Direction = ParameterDirection.Output;
            Komut.Parameters["@IDNO"].Direction = ParameterDirection.Output;
            // Komut.Parameters["@FIRMA"].Direction = ParameterDirection.Output;
            Komut.Parameters["@AD"].Direction = ParameterDirection.Input;
            Komut.Parameters["@PAROLA"].Direction = ParameterDirection.Input;

            Komut.Parameters["@AD"].Value = Adi;
            Komut.Parameters["@PAROLA"].Value = Parola;
            Komut.Connection.Open();
            Komut.ExecuteNonQuery();

            Liste = new ArrayList();
            Liste.Add(Komut.Parameters["@IDNO"].Value.ToString());
            Liste.Add(Komut.Parameters["@YETKI"].Value.ToString());
            Liste.Add(Komut.Parameters["@AD"].Value.ToString());
            // Liste.Add(Komut.Parameters["@FIRMA"].Value.ToString());

            Komut.Connection.Close();
        }
        public void BARSORGULA(int iddd)
        {
            OleDbCommand Komut = new OleDbCommand("BARKODSORGULA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@BARKODDURUM", OleDbType.Integer);

            Komut.Parameters["@BARKODDURUM"].Direction = ParameterDirection.Output;
            Komut.Parameters["@ID"].Direction = ParameterDirection.Input;

            Komut.Parameters["@ID"].Value = iddd;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();

            ListeCC = new ArrayList();
            ListeCC.Add(Komut.Parameters["@BARKODDURUM"].Value.ToString());

            Komut.Connection.Close();
        }
        public void PAKETSORGULA(int iddd)
        {
            OleDbCommand Komut = new OleDbCommand("PAKETSORGULA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@PAKETDURUM", OleDbType.Integer);

            Komut.Parameters["@PAKETDURUM"].Direction = ParameterDirection.Output;
            Komut.Parameters["@ID"].Direction = ParameterDirection.Input;

            Komut.Parameters["@ID"].Value = iddd;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();

            ListeCCP = new ArrayList();
            ListeCCP.Add(Komut.Parameters["@PAKETDURUM"].Value.ToString());

            Komut.Connection.Close();
        }

        public void perKaydet(string sube, string adsoyad)
        {
            OleDbCommand Komut = new OleDbCommand("PERKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@SUBE", OleDbType.Char);
            Komut.Parameters.Add("@ADSOYAD", OleDbType.VarChar);

            Komut.Parameters["@SUBE"].Value = sube;
            Komut.Parameters["@ADSOYAD"].Value = adsoyad;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void sysKaydet(string ekleyenn, DateTime tarihh, string saat, string yazii)
        {
            OleDbCommand Komut = new OleDbCommand("SYSEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@YAZI", OleDbType.VarChar);

            Komut.Parameters["@EKLEYEN"].Value = ekleyenn;
            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@SAAT"].Value = saat;
            Komut.Parameters["@YAZI"].Value = yazii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliisteKaydet(string fisno, string seri, DateTime istarih, string nott, string ekleyen, string eksaat, DateTime ektarih)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@ISTARIH", OleDbType.Date);
            Komut.Parameters.Add("@NOTTT", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@ISTARIH"].Value = istarih;
            Komut.Parameters["@NOTTT"].Value = nott;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@EKTARIH"].Value = ektarih;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void vakifozelkaydet(string grupp, string haliadd, int fisnoo, string serii, decimal enn, decimal boyy, decimal m22, string ekleyenn, DateTime tarihhh, string KUPENOOO)
        {
            OleDbCommand Komut = new OleDbCommand("VAKIFKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ISADI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Integer);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@EN", OleDbType.Decimal);
            Komut.Parameters.Add("@BOY", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@KUPENO", OleDbType.Char);


            Komut.Parameters["@ISADI"].Value = grupp;
            Komut.Parameters["@HALIAD"].Value = haliadd;
            Komut.Parameters["@FISNO"].Value = fisnoo;
            Komut.Parameters["@SERI"].Value = serii;
            Komut.Parameters["@EN"].Value = enn;
            Komut.Parameters["@BOY"].Value = boyy;
            Komut.Parameters["@M2"].Value = m22;
            Komut.Parameters["@EKLEYEN"].Value = ekleyenn;
            Komut.Parameters["@TARIH"].Value = tarihhh;
            Komut.Parameters["@KUPENO"].Value = KUPENOOO;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void vakifozelduzenle(int idd, string grupp, string haliadd, int fisnoo, string serii, decimal enn, decimal boyy, decimal m22, string kupenooo)

        {
            OleDbCommand Komut = new OleDbCommand("VAKIFDUZEN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ISADI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Integer);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@EN", OleDbType.Decimal);
            Komut.Parameters.Add("@BOY", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@KUPENO", OleDbType.Char);


            Komut.Parameters["@ID"].Value = idd;
            Komut.Parameters["@ISADI"].Value = grupp;
            Komut.Parameters["@HALIAD"].Value = haliadd;
            Komut.Parameters["@FISNO"].Value = fisnoo;
            Komut.Parameters["@SERI"].Value = serii;
            Komut.Parameters["@EN"].Value = enn;
            Komut.Parameters["@BOY"].Value = boyy;
            Komut.Parameters["@M2"].Value = m22;
            Komut.Parameters["@KUPENO"].Value = kupenooo;


            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yenidagitimduzenle(int idd, string AD, string SOYAD, string TE11, string TEL2, string CEP, string ADRESS, string ESKINOT, string YENINOT, string SEMT, string MAH, int SSIRA, int MSIRA, string SERVIS, int acilnott2)
        {
            OleDbCommand Komut = new OleDbCommand("DAGITIMYENIDUZENLEME11", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@YENINOT", OleDbType.VarChar);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@ACILNOT2", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = idd;
            Komut.Parameters["@AD"].Value = AD;
            Komut.Parameters["@SOYAD"].Value = SOYAD;
            Komut.Parameters["@TEL1"].Value = TE11;
            Komut.Parameters["@TEL2"].Value = TEL2;
            Komut.Parameters["@CEP"].Value = CEP;
            Komut.Parameters["@ADRES"].Value = ADRESS;
            Komut.Parameters["@NOT"].Value = ESKINOT;
            Komut.Parameters["@YENINOT"].Value = YENINOT;
            Komut.Parameters["@SEMTAD"].Value = SEMT;
            Komut.Parameters["@MAHAD"].Value = MAH;
            Komut.Parameters["@SRIRA"].Value = SSIRA;
            Komut.Parameters["@MSIRA"].Value = MSIRA;
            Komut.Parameters["@SERVIS"].Value = SERVIS;
            Komut.Parameters["@ACILNOT2"].Value = acilnott2;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void vakifCENTIKKduzenle(int idd, int centikk)
        {
            OleDbCommand Komut = new OleDbCommand("VAKIFCENTIKDUZEN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@CENTIK", OleDbType.Char);



            Komut.Parameters["@ID"].Value = idd;
            Komut.Parameters["@CENTIK"].Value = centikk;



            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliisteKaydetAAA(string fisno, string seri, DateTime istarih, string nott, string ekleyen, string eksaat, DateTime ektarih, string MUSNOOO)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISTEKAYDETAA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@ISTARIH", OleDbType.Date);
            Komut.Parameters.Add("@NOTTT", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@MUSNO", OleDbType.Char);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@ISTARIH"].Value = istarih;
            Komut.Parameters["@NOTTT"].Value = nott;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@MUSNO"].Value = MUSNOOO;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasakatKaydet(string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasakatKaydetatipi(string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void halifiyatKaydet(string hfiyat)
        {
            OleDbCommand Komut = new OleDbCommand("HALIFIYATKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@AD", OleDbType.Char);

            Komut.Parameters["@AD"].Value = hfiyat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void haliislemKaydet(string hislme)
        {
            OleDbCommand Komut = new OleDbCommand("HALIISLEMKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ISLEM", OleDbType.Char);

            Komut.Parameters["@ISLEM"].Value = hislme;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KASAKAYDETgiren(DateTime tarihh, string gelirtur, string kategori, string altkategori, string aciklama, string cinsi, decimal tutar, int DURUMM, int borcdurum, string ekleyen, DateTime ektarih, string eksaat)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETGELEN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@GELIRTUR", OleDbType.Char);
            Komut.Parameters.Add("@KATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ALTKATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);
            Komut.Parameters.Add("@CINSI", OleDbType.Char);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@BORCDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@GELIRTUR"].Value = gelirtur;
            Komut.Parameters["@KATEGORI"].Value = kategori;
            Komut.Parameters["@ALTKATEGORI"].Value = altkategori;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;
            Komut.Parameters["@CINSI"].Value = cinsi;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@DURUM"].Value = DURUMM;
            Komut.Parameters["@BORCDURUM"].Value = borcdurum;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KASAKAYDETislem(DateTime tarihh, string kategori, string altkategori, string aciklama, decimal tutar, DateTime ektarih, string eksaat, string ekleeyn, string biladi, string mac, string yerelip, string sabitip)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETGELENISLEM", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@KATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ALTKATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@SILTARIH", OleDbType.Date);
            Komut.Parameters.Add("@SILSAAT", OleDbType.Char);
            Komut.Parameters.Add("@SILKULLANICI", OleDbType.Char);
            Komut.Parameters.Add("@BILADI", OleDbType.Char);
            Komut.Parameters.Add("@MAC", OleDbType.Char);
            Komut.Parameters.Add("@YERELIP", OleDbType.Char);
            Komut.Parameters.Add("@SABITIP", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@KATEGORI"].Value = kategori;
            Komut.Parameters["@ALTKATEGORI"].Value = altkategori;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@SILTARIH"].Value = ektarih;
            Komut.Parameters["@SILSAAT"].Value = eksaat;
            Komut.Parameters["@SILKULLANICI"].Value = ekleeyn;
            Komut.Parameters["@BILADI"].Value = biladi;
            Komut.Parameters["@MAC"].Value = mac;
            Komut.Parameters["@YERELIP"].Value = yerelip;
            Komut.Parameters["@SABITIP"].Value = sabitip;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void mahalleekle(string semtad, int ssira, string mahllead, int msira, string servis1, string servis2, int siraiki, int sirauc)
        {
            OleDbCommand Komut = new OleDbCommand("MAHEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);

            Komut.Parameters["@SEMTAD"].Value = semtad;
            Komut.Parameters["@SSIRA"].Value = ssira;
            Komut.Parameters["@MAHAD"].Value = mahllead;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@SERVIS"].Value = servis1;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@SSIRAIKI"].Value = siraiki;
            Komut.Parameters["@SSIRAUC"].Value = sirauc;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void KASAKAYDETgirenatipi(DateTime tarihh, string gelirtur, string kategori, string altkategori, string aciklama, string cinsi, decimal tutar, int DURUMM, int borcdurum, string ekleyen, DateTime ektarih, string eksaat)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETGELENATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@GELIRTUR", OleDbType.Char);
            Komut.Parameters.Add("@KATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ALTKATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);
            Komut.Parameters.Add("@CINSI", OleDbType.Char);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@BORCDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@GELIRTUR"].Value = gelirtur;
            Komut.Parameters["@KATEGORI"].Value = kategori;
            Komut.Parameters["@ALTKATEGORI"].Value = altkategori;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;
            Komut.Parameters["@CINSI"].Value = cinsi;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@DURUM"].Value = DURUMM;
            Komut.Parameters["@BORCDURUM"].Value = borcdurum;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void odemeaaa(DateTime tarihh, string kategori, int katiid, string kategori2, decimal miktarr, string aciklama, string noot, string ekleyen, DateTime ektarih)
        {
            OleDbCommand Komut = new OleDbCommand("ODEMEKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@KATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@KATID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI2", OleDbType.Char);
            Komut.Parameters.Add("@MIKTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.Char);
            Komut.Parameters.Add("@NOOT", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);

            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@KATEGORI"].Value = kategori;
            Komut.Parameters["@KATID"].Value = katiid;
            Komut.Parameters["@KATEGORI2"].Value = kategori2;
            Komut.Parameters["@MIKTAR"].Value = miktarr;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;
            Komut.Parameters["@NOOT"].Value = noot;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void odemeaaaKATEGOR(string kategori)
        {
            OleDbCommand Komut = new OleDbCommand("ODEMEKATEGORI", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORIEK", OleDbType.Char);

            Komut.Parameters["@KATEGORIEK"].Value = kategori;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void buolarmi()
        {
        }
        public void giderkatKaydet(string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void giderkatKaydetatipi(string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKAYDETPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasaaltkatKaydet(string kategorii, string altkat)
        {
            OleDbCommand Komut = new OleDbCommand("KASAALTKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@ALTKAT", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@ALTKAT"].Value = altkat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasaaltkatKaydetatipi(string kategorii, string altkat)
        {
            OleDbCommand Komut = new OleDbCommand("KASAALTKAYDETPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@ALTKAT", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@ALTKAT"].Value = altkat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void gideraltkatKaydet(string kategorii, string altkat)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERALTKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@ALTKAT", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@ALTKAT"].Value = altkat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void gideraltkatKaydetatipi(string kategorii, string altkat)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERALTKAYDETPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@ALTKAT", OleDbType.VarChar);

            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@ALTKAT"].Value = altkat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasaKaydet(string kategorii, string altkat)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@KATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ALTKATEGORI", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);
            Komut.Parameters.Add("@CINSI", OleDbType.Char);
            Komut.Parameters.Add("@TUTAR", OleDbType.Decimal);
            Komut.Parameters.Add("@BORCDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = kategorii;
            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@ALTKATEGORI"].Value = altkat;
            Komut.Parameters["@ACIKLAMA"].Value = altkat;
            Komut.Parameters["@CINSI"].Value = altkat;
            Komut.Parameters["@TUTAR"].Value = altkat;
            Komut.Parameters["@BORCDURUM"].Value = altkat;
            Komut.Parameters["@EKLEYEN"].Value = altkat;
            Komut.Parameters["@EKTARIH"].Value = altkat;
            Komut.Parameters["@EKSAAT"].Value = altkat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void FabrikatakipKaydet(string KONUU, string BASLIKK, DateTime TARIHH, string SAAT, string EKLEYEN)
        {
            OleDbCommand Komut = new OleDbCommand("TAKIPKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KONU", OleDbType.Char);
            Komut.Parameters.Add("@BASLIK", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);

            Komut.Parameters["@KONU"].Value = KONUU;
            Komut.Parameters["@BASLIK"].Value = BASLIKK;
            Komut.Parameters["@TARIH"].Value = TARIHH;
            Komut.Parameters["@SAAT"].Value = SAAT;
            Komut.Parameters["@EKLEYEN"].Value = EKLEYEN;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasakatDuzenle(int IDD, string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETDUZENP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void servisackapaaydettt(int IDD, int bb1, int bb2, int bb3, int bb4)
        {
            OleDbCommand Komut = new OleDbCommand("SERVISACKAPAKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@B1", OleDbType.Integer);
            Komut.Parameters.Add("@B2", OleDbType.Integer);
            Komut.Parameters.Add("@B3", OleDbType.Integer);
            Komut.Parameters.Add("@B4", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@B1"].Value = bb1;
            Komut.Parameters["@B2"].Value = bb2;
            Komut.Parameters["@B3"].Value = bb3;
            Komut.Parameters["@B4"].Value = bb4;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void lekekaydet(int IDD, int resdurum)
        {
            OleDbCommand Komut = new OleDbCommand("LEKEKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@LEKE", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@LEKE"].Value = resdurum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void resimkaydet(int IDD, int resdurum, DateTime tarihh, string ekleyen, string saat)
        {
            OleDbCommand Komut = new OleDbCommand("RESIMKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@RESIMDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@RESIMTARIH", OleDbType.Date);
            Komut.Parameters.Add("@RESIMEKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@RESIMSAAT", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@RESIMDURUM"].Value = resdurum;
            Komut.Parameters["@RESIMTARIH"].Value = tarihh;
            Komut.Parameters["@RESIMEKLEYEN"].Value = ekleyen;
            Komut.Parameters["@RESIMSAAT"].Value = saat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void overlokkaydet(int IDD, int resdurum, DateTime tarihh, string ekleyen)
        {
            OleDbCommand Komut = new OleDbCommand("OVERLOKKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@OVERLOK", OleDbType.Integer);
            Komut.Parameters.Add("@OVERLOKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@OVERLOKATAN", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@OVERLOK"].Value = resdurum;
            Komut.Parameters["@OVERLOKTARIH"].Value = tarihh;
            Komut.Parameters["@OVERLOKATAN"].Value = ekleyen;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kasakatDuzenleatipi(int IDD, string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("KASAKAYDETDUZENPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BAHARDAGITIMDuzenle(int IDD, decimal M22, decimal TUTARAA, decimal TUTARBB, decimal TUTARCC)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARDAGITIMDUZELT", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARA", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARB", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARC", OleDbType.Decimal);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@M2"].Value = M22;
            Komut.Parameters["@TUTARA"].Value = TUTARAA;
            Komut.Parameters["@TUTARB"].Value = TUTARBB;
            Komut.Parameters["@TUTARC"].Value = TUTARCC;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BAHARhalirandevu(int IDD, int acill, DateTime aciltarih, string acilnot)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARHALIISTE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);
            Komut.Parameters.Add("@ACILTARIH", OleDbType.Date);
            Komut.Parameters.Add("@ACILNOT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@ACIL"].Value = acill;
            Komut.Parameters["@ACILTARIH"].Value = aciltarih;
            Komut.Parameters["@ACILNOT"].Value = acilnot;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BAHARhalirandevufbbb(int IDD, int acill, string acilnot)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARHALIISTEFB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FBDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@FBNOT", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@FBDURUM"].Value = acill;
            Komut.Parameters["@FBNOT"].Value = acilnot;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BAHARhalirandevuAA(int IDD, int acill)
        {
            OleDbCommand Komut = new OleDbCommand("BAHARHALIISTEAA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@ACIL"].Value = acill;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void giderkatDuzenle(int IDD, string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKAYDETDUZENP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void giderkatDuzenleatipi(int IDD, string kategorii)
        {
            OleDbCommand Komut = new OleDbCommand("GIDERKAYDETDUZENPATIP", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@KATEGORI"].Value = kategorii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void barkodDuzenle(int IDD, int durumm, DateTime tarihh, string saat, string ustabasii)
        {
            OleDbCommand Komut = new OleDbCommand("BARKODISLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@BARKODDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@BARTARIH", OleDbType.Date);
            Komut.Parameters.Add("@BARSAAT", OleDbType.Char);
            Komut.Parameters.Add("@BARUSTABASI", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@BARKODDURUM"].Value = durumm;
            Komut.Parameters["@BARTARIH"].Value = tarihh;
            Komut.Parameters["@BARSAAT"].Value = saat;
            Komut.Parameters["@BARUSTABASI"].Value = ustabasii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void PAKETDuzenle(int IDD, int durumm, DateTime tarihh, string saat, string ustabasii)
        {
            OleDbCommand Komut = new OleDbCommand("PAKETISLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@PAKETDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@PAKETTARIH", OleDbType.Date);
            Komut.Parameters.Add("@PAKETSAAT", OleDbType.Char);
            Komut.Parameters.Add("@PAKETUSTABASI", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@PAKETDURUM"].Value = durumm;
            Komut.Parameters["@PAKETTARIH"].Value = tarihh;
            Komut.Parameters["@PAKETSAAT"].Value = saat;
            Komut.Parameters["@PAKETUSTABASI"].Value = ustabasii;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public DataView kasakatgetir()
        {
            string Sql = "SELECT * FROM KASAKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasakatgetiratipi()
        {
            string Sql = "SELECT * FROM KASAKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView sysgetir()
        {
            string Sql = "SELECT * FROM syswin32";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BMUsteridagitimgetir(string MUSSSS)
        {
            string Sql = "SELECT * FROM BMUSTERIDAGITIM WHERE MUSTERINO =  " + "'" + MUSSSS + "'" +
                         "AND DURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BMUsteridagitimgetirikitarih(string MUSSSS, DateTime Bastar, DateTime Bittar)
        {
            string Sql = "  SELECT * FROM BMUSTERIDAGITIM " +
                          " WHERE MUSTERINO =" + "'" + MUSSSS + "'" +
                          " AND (TARIH BETWEEN   " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")" +
                            "AND DURUM=0";
            //  string Sql = "SELECT * FROM BMUSTERIDAGITIM WHERE MUSTERINO =  " + "'" + MUSSSS + "'" +
            //             "AND DURUM=0";
            //  "   FROM musteri " +
            //  "	WHERE DAGONAY=1 " +
            //  "   AND DAGTAR =" + "'" + Tarih + "'" +
            // "   AND SERVIS =" + "'" + serviis + "'" +
            // "   ORDER BY SRIRA ";
            //  "	WHERE DAGONAY=1 " +
            //  "   AND  ( DAGTAR BETWEEN  " + "'" + Bastar + "'" + " AND   " + "'" + Bittar + "'" + ")";


            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView BMUsteriTAHSilatgetir(string MUSSSS)
        {
            string Sql = "SELECT * FROM BMUSTERITAHSILAT WHERE MUSTERINO =  " + "'" + MUSSSS + "'" +
                         "AND DURUM=0";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView haliadgetir()
        {
            string Sql = "SELECT * FROM HALIAD";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView odemecombogetirrr()
        {
            string Sql = "SELECT * FROM ODEMEKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView haliislemgetir()
        {
            string Sql = "SELECT * FROM HALIISLEM";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView giderkatgetir()
        {
            string Sql = "SELECT * FROM GIDERKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView giderkatgetiratipi()
        {
            string Sql = "SELECT * FROM GIDERKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }

        public DataView kasaaltkatgetir()
        {
            string Sql = "SELECT * FROM KASAALTKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView kasaaltkatgetiratipi()
        {
            string Sql = "SELECT * FROM KASAALTKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Gideraltkatgetir()
        {
            string Sql = "SELECT * FROM GIDERALTKAT";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView TUMENAFgetir()
        {
            string Sql = "SELECT * FROM ESNAFL";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView Gideraltkatgetiratipi()
        {
            string Sql = "SELECT * FROM GIDERALTKATATIP";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView B3servisgetirr()
        {
            string Sql = "SELECT * FROM B3";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView B2servisgetirr()
        {
            string Sql = "SELECT * FROM B2";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public DataView B1servisgetirr()
        {
            string Sql = "SELECT * FROM B1";

            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public void AMusteriKaydet(string fisno, string seri, DateTime tarih, string ekleyen, string firma, string musteri, int tekrar, int iptalll)
        {
            OleDbCommand Komut = new OleDbCommand("AHALIKAYDETB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@FIRMA", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@IPTAL", OleDbType.Integer);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@FIRMA"].Value = firma;
            Komut.Parameters["@MUSTERINO"].Value = musteri;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@IPTAL"].Value = iptalll;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void webesnafkaydet(string esnaf, string kodd, string tell, string cepp, string adress, string semmt, int ssira, string mahh, int mahsira, string serviss, string add, string paraola, int esdurum)
        {
            OleDbCommand Komut = new OleDbCommand("ESNAFWEBTANIM", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ESNAF", OleDbType.VarChar);
            Komut.Parameters.Add("@KOD", OleDbType.Char);
            Komut.Parameters.Add("@TEL", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@SEMT", OleDbType.VarChar);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAH", OleDbType.VarChar);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.VarChar);
            Komut.Parameters.Add("@PAROLA", OleDbType.VarChar);
            Komut.Parameters.Add("@ESDURUM", OleDbType.Integer);

            Komut.Parameters["@ESNAF"].Value = esnaf;
            Komut.Parameters["@KOD"].Value = kodd;
            Komut.Parameters["@TEL"].Value = tell;
            Komut.Parameters["@CEP"].Value = cepp;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@SEMT"].Value = semmt;
            Komut.Parameters["@SRIRA"].Value = ssira;
            Komut.Parameters["@MAH"].Value = mahh;
            Komut.Parameters["@MSIRA"].Value = mahsira;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@AD"].Value = add;
            Komut.Parameters["@PAROLA"].Value = paraola;
            Komut.Parameters["@ESDURUM"].Value = esdurum;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BMusteridagitimKaydet(DateTime tarih, string ekleyen, string eksaat, decimal m22, decimal tutaraa, decimal tutarbb, decimal tutarcc, string musnooo)
        {
            OleDbCommand Komut = new OleDbCommand("BMUSTERIKAYDETDAGITIMB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARA", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARB", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARC", OleDbType.Decimal);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@M2"].Value = m22;
            Komut.Parameters["@TUTARA"].Value = tutaraa;
            Komut.Parameters["@TUTARB"].Value = tutarbb;
            Komut.Parameters["@TUTARC"].Value = tutarcc;
            Komut.Parameters["@MUSTERINO"].Value = musnooo;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BMusteriKaydet(string fisno, string seri, DateTime tarih, string firma, string musteri, int DURUMM, string ekleyen, DateTime ektarih, string eksaat, int tekrarr)
        {
            OleDbCommand Komut = new OleDbCommand("BHALIKAYDETB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@FIRMA", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.Char);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@FIRMA"].Value = firma;
            Komut.Parameters["@MUSTERINO"].Value = musteri;
            Komut.Parameters["@DURUM"].Value = DURUMM;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@TEKRAR"].Value = tekrarr;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void smsKaydetAA(string telefonn, string smss, string musteriid, string ekleyen, DateTime ektarih, string eksaat)
        {
            OleDbCommand Komut = new OleDbCommand("SMSKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TELEFON", OleDbType.Char);
            Komut.Parameters.Add("@SMS", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERIID", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.VarChar);

            Komut.Parameters["@TELEFON"].Value = telefonn;
            Komut.Parameters["@SMS"].Value = smss;
            Komut.Parameters["@MUSTERIID"].Value = musteriid;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void smsKaydet(string senderrr, string receiverrr, string msggg, string gonderenn, string gonnnid)
        {
            OleDbCommand Komut = new OleDbCommand("SMSKAYDET", connSMS);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@sender", OleDbType.VarChar);
            Komut.Parameters.Add("@receiver", OleDbType.VarChar);
            Komut.Parameters.Add("@msg", OleDbType.VarChar);
            Komut.Parameters.Add("@status", OleDbType.VarChar);
            Komut.Parameters.Add("@msgtype", OleDbType.VarChar);
            Komut.Parameters.Add("@gonderen", OleDbType.VarChar);
            Komut.Parameters.Add("@gonid", OleDbType.VarChar);

            Komut.Parameters["@sender"].Value = senderrr;
            Komut.Parameters["@receiver"].Value = receiverrr;
            Komut.Parameters["@msg"].Value = msggg;
            Komut.Parameters["@status"].Value = "send";
            Komut.Parameters["@msgtype"].Value = "SMS:TEXT";
            Komut.Parameters["@gonderen"].Value = gonderenn;
            Komut.Parameters["@gonid"].Value = gonnnid;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void AfisKaydet(string fisid, string fisno, string seri, string ekleyen, DateTime tarih, string firma, string musteri, string haliadd, string islemm, float fiyatt, float adet, float m22, float tutar, int tekrarr)

        {
            OleDbCommand Komut = new OleDbCommand("AFISKAYDETB", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISID", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@FIRMA", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@ISLEM", OleDbType.Char);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@ADET", OleDbType.Single);
            Komut.Parameters.Add("@M2", OleDbType.Single);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);

            Komut.Parameters["@FISID"].Value = fisid;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@FIRMA"].Value = firma;
            Komut.Parameters["@MUSTERINO"].Value = musteri;
            Komut.Parameters["@HALIAD"].Value = haliadd;
            Komut.Parameters["@ISLEM"].Value = islemm;
            Komut.Parameters["@FIYAT"].Value = fiyatt;
            Komut.Parameters["@ADET"].Value = adet;
            Komut.Parameters["@M2"].Value = m22;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@TEKRAR"].Value = tekrarr;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void fihristkaydet(string add, string soyad, string tel, string tel1, string cepp, string adress, string nott)
        {
            OleDbCommand Komut = new OleDbCommand("FIHRISTKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.VarChar);
            Komut.Parameters.Add("@NOTT", OleDbType.VarChar);

            Komut.Parameters["@AD"].Value = add;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL"].Value = tel;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@CEP"].Value = cepp;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@NOTT"].Value = nott;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void bHaliKaydetbaharcc(string fisno, string seri, string haliad, string islem, string musterino, string musteriid, string adet, string adetb, DateTime tarihh, string ekleyen, DateTime ektarih, string eksaat, int tekrar, decimal fiyat1, decimal fiyat2, decimal fiyat3, decimal M22, decimal TUTARAA, decimal TUTARBB, decimal TUTARCC)
        {
            OleDbCommand Komut = new OleDbCommand("BHALIKAYDET22", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@ISLEM", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERIID", OleDbType.Char);
            Komut.Parameters.Add("@ADET", OleDbType.Char);
            Komut.Parameters.Add("@ADETB", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT1", OleDbType.Decimal);
            Komut.Parameters.Add("@FIYAT2", OleDbType.Decimal);
            Komut.Parameters.Add("@FIYAT3", OleDbType.Decimal);
            Komut.Parameters.Add("@M2", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARA", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARB", OleDbType.Decimal);
            Komut.Parameters.Add("@TUTARC", OleDbType.Decimal);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islem;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@MUSTERIID"].Value = musteriid;
            Komut.Parameters["@ADET"].Value = adet;
            Komut.Parameters["@ADETB"].Value = adetb;
            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@FIYAT1"].Value = fiyat1;
            Komut.Parameters["@FIYAT2"].Value = fiyat2;
            Komut.Parameters["@FIYAT3"].Value = fiyat3;
            Komut.Parameters["@M2"].Value = M22;
            Komut.Parameters["@TUTARA"].Value = TUTARAA;
            Komut.Parameters["@TUTARB"].Value = TUTARBB;
            Komut.Parameters["@TUTARC"].Value = TUTARCC;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void bHaliKaydetbahar(string fisno, string seri, string haliad, string islem, string musterino, string musteriid, string adet, string adetb, DateTime tarihh, string ekleyen, DateTime ektarih, string eksaat, int tekrar, decimal fiyat1, decimal fiyat2, decimal fiyat3)
        {
            OleDbCommand Komut = new OleDbCommand("BHALIKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;

            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.Char);
            Komut.Parameters.Add("@ISLEM", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERIID", OleDbType.Char);
            Komut.Parameters.Add("@ADET", OleDbType.Char);
            Komut.Parameters.Add("@ADETB", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@EKSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@FIYAT1", OleDbType.Decimal);
            Komut.Parameters.Add("@FIYAT2", OleDbType.Decimal);
            Komut.Parameters.Add("@FIYAT3", OleDbType.Decimal);

            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islem;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@MUSTERIID"].Value = musteriid;
            Komut.Parameters["@ADET"].Value = adet;
            Komut.Parameters["@ADETB"].Value = adetb;
            Komut.Parameters["@TARIH"].Value = tarihh;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKTARIH"].Value = ektarih;
            Komut.Parameters["@EKSAAT"].Value = eksaat;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@FIYAT1"].Value = fiyat1;
            Komut.Parameters["@FIYAT2"].Value = fiyat2;
            Komut.Parameters["@FIYAT3"].Value = fiyat3;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yerindeyikamaKaydet(int musterino, string fisno, string seri, string haliad, string islem, float fiyat, string haliekleyen, DateTime ytarihh, float Afiyat)
        {
            OleDbCommand Komut = new OleDbCommand("YERINDEYIKAMAEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.VarChar);
            Komut.Parameters.Add("@ISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.VarChar);
            Komut.Parameters.Add("@EKTARIH", OleDbType.Date);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Single);

            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islem;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@EKLEYEN"].Value = haliekleyen;
            Komut.Parameters["@EKTARIH"].Value = ytarihh;
            Komut.Parameters["@AFIYAT"].Value = Afiyat;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void HaliKaydet(int musterino, int fisno, string seri, string sube, string haliad, string islem, float fiyat, string adet, string adetb, float m2, float tutar, string haliekleyen, string metrekareonay, string noot, string havvuz, string ustabb, string partii, DateTime ytarihh, string asofor, string amavin, string amavin1, string servis, string yikamad, float Afiyat, DateTime alistarihh, int patdurum, string patesnaf, string patesnafid)
        {
            OleDbCommand Komut = new OleDbCommand("HALIKAYDETD", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Integer);
            Komut.Parameters.Add("@FISNO", OleDbType.Integer);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@SUBE", OleDbType.Char);
            Komut.Parameters.Add("@HALIAD", OleDbType.VarChar);
            Komut.Parameters.Add("@ISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@ADET", OleDbType.Char);
            Komut.Parameters.Add("@ADETB", OleDbType.Char);
            Komut.Parameters.Add("@M2", OleDbType.Single);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@HALIEKLEYEN", OleDbType.VarChar);
            Komut.Parameters.Add("@METREKAREONAY", OleDbType.VarChar);
            Komut.Parameters.Add("@NOOT", OleDbType.VarChar);
            Komut.Parameters.Add("@HAVUZ", OleDbType.Char);
            Komut.Parameters.Add("@USTAB", OleDbType.VarChar);
            Komut.Parameters.Add("@PARTI", OleDbType.Char);
            Komut.Parameters.Add("@YTARIH", OleDbType.Date);
            Komut.Parameters.Add("@ASOFOR", OleDbType.VarChar);
            Komut.Parameters.Add("@AMAVIN", OleDbType.VarChar);
            Komut.Parameters.Add("@AMAVIN1", OleDbType.VarChar);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@YIKAMAD", OleDbType.Char);
            Komut.Parameters.Add("@AFIYAT", OleDbType.Single);
            Komut.Parameters.Add("@ALISTARIH", OleDbType.Date);
            Komut.Parameters.Add("@PATDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@PATESNAF", OleDbType.VarChar);
            Komut.Parameters.Add("@PATID", OleDbType.Integer);

            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@FISNO"].Value = fisno;
            Komut.Parameters["@SERI"].Value = seri;
            Komut.Parameters["@SUBE"].Value = sube;
            Komut.Parameters["@HALIAD"].Value = haliad;
            Komut.Parameters["@ISLEM"].Value = islem;
            Komut.Parameters["@FIYAT"].Value = fiyat;
            Komut.Parameters["@ADET"].Value = adet;
            Komut.Parameters["@ADETB"].Value = adetb;
            Komut.Parameters["@M2"].Value = m2;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@HALIEKLEYEN"].Value = haliekleyen;
            Komut.Parameters["@METREKAREONAY"].Value = metrekareonay;
            Komut.Parameters["@NOOT"].Value = noot;
            Komut.Parameters["@HAVUZ"].Value = havvuz;
            Komut.Parameters["@USTAB"].Value = ustabb;
            Komut.Parameters["@PARTI"].Value = partii;
            Komut.Parameters["@YTARIH"].Value = ytarihh;
            Komut.Parameters["@ASOFOR"].Value = asofor;
            Komut.Parameters["@AMAVIN"].Value = amavin;
            Komut.Parameters["@AMAVIN1"].Value = amavin1;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@YIKAMAD"].Value = yikamad;
            Komut.Parameters["@AFIYAT"].Value = Afiyat;
            Komut.Parameters["@ALISTARIH"].Value = alistarihh;
            Komut.Parameters["@PATDURUM"].Value = patdurum;
            Komut.Parameters["@PATESNAF"].Value = patesnaf;
            Komut.Parameters["@PATID"].Value = patesnafid;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void TahsilKaydet(int esid, float tutar, string makbuz, DateTime tarih, string taheden, string tgiren, string aciklama)
        {
            OleDbCommand Komut = new OleDbCommand("TAHKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ESID", OleDbType.Integer);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@MAKBUZ", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@TAHEDEN", OleDbType.Char);
            Komut.Parameters.Add("@TGIREN", OleDbType.Char);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);

            Komut.Parameters["@ESID"].Value = esid;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@MAKBUZ"].Value = makbuz;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@TAHEDEN"].Value = taheden;
            Komut.Parameters["@TGIREN"].Value = tgiren;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yaziciKaydet(string fisnoo, string serii, DateTime dagtarr, float tutarr, int durumm)
        {
            OleDbCommand Komut = new OleDbCommand("YAZKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FISNO", OleDbType.Char);
            Komut.Parameters.Add("@SERI", OleDbType.Char);
            Komut.Parameters.Add("@DAGTAR", OleDbType.Date);
            Komut.Parameters.Add("@FIYAT", OleDbType.Single);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);

            Komut.Parameters["@FISNO"].Value = fisnoo;
            Komut.Parameters["@SERI"].Value = serii;
            Komut.Parameters["@DAGTAR"].Value = dagtarr;
            Komut.Parameters["@FIYAT"].Value = tutarr;
            Komut.Parameters["@DURUM"].Value = durumm;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void yikamatanimla(DateTime tarr, string ustabasil, string personelll, string ekleyenN, int kotaa)
        {
            OleDbCommand Komut = new OleDbCommand("YIKAMAKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@USTABASI", OleDbType.Char);
            Komut.Parameters.Add("@PERSONEL", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@KOTA", OleDbType.Integer);

            Komut.Parameters["@TARIH"].Value = tarr;
            Komut.Parameters["@USTABASI"].Value = ustabasil;
            Komut.Parameters["@PERSONEL"].Value = personelll;
            Komut.Parameters["@EKLEYEN"].Value = ekleyenN;
            Komut.Parameters["@kota"].Value = kotaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void paketlemetanimla(DateTime tarr, string ustabasil, string personelll, string ekleyenN, int kotaa)
        {
            OleDbCommand Komut = new OleDbCommand("PAKETKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@USTABASI", OleDbType.Char);
            Komut.Parameters.Add("@PERSONEL", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@KOTA", OleDbType.Integer);

            Komut.Parameters["@TARIH"].Value = tarr;
            Komut.Parameters["@USTABASI"].Value = ustabasil;
            Komut.Parameters["@PERSONEL"].Value = personelll;
            Komut.Parameters["@EKLEYEN"].Value = ekleyenN;
            Komut.Parameters["@KOTA"].Value = kotaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void toplayantanimla(DateTime tarr, string ustabasil, string personelll, string ekleyenN, int kotaa)
        {
            OleDbCommand Komut = new OleDbCommand("TOPLAYANKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@USTABASI", OleDbType.Char);
            Komut.Parameters.Add("@PERSONEL", OleDbType.Char);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.Char);
            Komut.Parameters.Add("@KOTA", OleDbType.Integer);

            Komut.Parameters["@TARIH"].Value = tarr;
            Komut.Parameters["@USTABASI"].Value = ustabasil;
            Komut.Parameters["@PERSONEL"].Value = personelll;
            Komut.Parameters["@EKLEYEN"].Value = ekleyenN;
            Komut.Parameters["@KOTA"].Value = kotaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void ATahsilKaydet(string esnaf, string musterino, float tutar, string makbuz, string tahsileden, DateTime tarih, string aciklama, string teden)
        {
            OleDbCommand Komut = new OleDbCommand("ATAHKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ESNAF", OleDbType.Char);
            Komut.Parameters.Add("@MUSTERINO", OleDbType.Char);
            Komut.Parameters.Add("@TUTAR", OleDbType.Single);
            Komut.Parameters.Add("@MAKBUZNO", OleDbType.Char);
            Komut.Parameters.Add("@TAHSILEDEN", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@ACIKLAMA", OleDbType.VarChar);
            Komut.Parameters.Add("@TE", OleDbType.Char);

            Komut.Parameters["@ESNAF"].Value = esnaf;
            Komut.Parameters["@MUSTERINO"].Value = musterino;
            Komut.Parameters["@TUTAR"].Value = tutar;
            Komut.Parameters["@MAKBUZNO"].Value = makbuz;
            Komut.Parameters["@TAHSILEDEN"].Value = tahsileden;
            Komut.Parameters["@TARIH"].Value = tarih;
            Komut.Parameters["@ACIKLAMA"].Value = aciklama;
            Komut.Parameters["@TE"].Value = teden;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void adresduzen(string ID, string ad, string soyad, string tel1, string tel2, string cep, string adres, DateTime tar, string semtad, int ssira, string mahad, int msira, string servis, string not, int kiptal, int isoran, int sorun, string sorunnot, int KKtekrar, int acil, string yeninot, int ucretsizz, int UCRETDURRRR, int indirimdurrrr, int ozelnuuu, int enternett, string servis2, int fanti, int Fnormalanti, DateTime ttarih, int iptal22, int EKADRESS, string EKADRESALANNN, int acillnot1, int acillnot2, int bayram, int sksiraiki, int sksirauc)
        {
            OleDbCommand Komut = new OleDbCommand("ADRESDUZENBCDEFGKKM1234567810", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@IPTAL", OleDbType.Integer);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUNNOT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);
            Komut.Parameters.Add("@YENINOT", OleDbType.VarChar);
            Komut.Parameters.Add("@UCRETSIZ", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@INDIRIMDUR", OleDbType.Integer);
            Komut.Parameters.Add("@OZELNO", OleDbType.Integer);
            Komut.Parameters.Add("@INTERNET", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@ANTI", OleDbType.Integer);
            Komut.Parameters.Add("@NORMALANTI", OleDbType.Integer);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);
            Komut.Parameters.Add("@IPTAL2", OleDbType.Integer);
            Komut.Parameters.Add("@EKADRES", OleDbType.Integer);
            Komut.Parameters.Add("@EKADRESALAN", OleDbType.Char);
            Komut.Parameters.Add("@ACILNOT1", OleDbType.Integer);
            Komut.Parameters.Add("@ACILNOT2", OleDbType.Integer);
            Komut.Parameters.Add("@BAYRAMDANSONRA", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@TARIH"].Value = tar;
            Komut.Parameters["@SEMTAD"].Value = semtad;
            Komut.Parameters["@SRIRA"].Value = ssira;
            Komut.Parameters["@MAHAD"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@NOT"].Value = not;
            Komut.Parameters["@IPTAL"].Value = kiptal;
            Komut.Parameters["@ISORAN"].Value = isoran;
            Komut.Parameters["@SORUN"].Value = sorun;
            Komut.Parameters["@SORUNNOT"].Value = sorunnot;
            Komut.Parameters["@TEKRAR"].Value = KKtekrar;
            Komut.Parameters["@ACIL"].Value = acil;
            Komut.Parameters["@YENINOT"].Value = yeninot;
            Komut.Parameters["@UCRETSIZ"].Value = ucretsizz;
            Komut.Parameters["@UCRETDURUM"].Value = UCRETDURRRR;
            Komut.Parameters["@INDIRIMDUR"].Value = indirimdurrrr;
            Komut.Parameters["@OZELNO"].Value = ozelnuuu;
            Komut.Parameters["@INTERNET"].Value = enternett;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@ANTI"].Value = fanti;
            Komut.Parameters["@NORMALANTI"].Value = Fnormalanti;
            Komut.Parameters["@TTARIH"].Value = ttarih;
            Komut.Parameters["@IPTAL2"].Value = iptal22;
            Komut.Parameters["@EKADRES"].Value = EKADRESS;
            Komut.Parameters["@EKADRESALAN"].Value = EKADRESALANNN;
            Komut.Parameters["@ACILNOT1"].Value = acillnot1;
            Komut.Parameters["@ACILNOT2"].Value = acillnot2;
            Komut.Parameters["@BAYRAMDANSONRA"].Value = bayram;
            Komut.Parameters["@SSIRAIKI"].Value = sksiraiki;
            Komut.Parameters["@SSIRAUC"].Value = sksirauc;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void SMSduzen(string ID, int SMSS)
        {
            OleDbCommand Komut = new OleDbCommand("SMSDUZEN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SMS", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SMS"].Value = SMSS;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BARCODEduzen(string ID, int BARRRR)
        {
            OleDbCommand Komut = new OleDbCommand("BARCODEDUZEN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@BARCODE", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@BARCODE"].Value = BARRRR;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void SMSduzenMEtin(string ID, string metin1, string metin2, string smsbaslikk)
        {
            OleDbCommand Komut = new OleDbCommand("SMSDUZENMETIN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SMSMETIN1", OleDbType.VarChar);
            Komut.Parameters.Add("@SMSMETIN2", OleDbType.VarChar);
            Komut.Parameters.Add("@SMSBASLIK", OleDbType.VarChar);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@SMSMETIN1"].Value = metin1;
            Komut.Parameters["@SMSMETIN2"].Value = metin2;
            Komut.Parameters["@SMSBASLIK"].Value = smsbaslikk;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void BARCODEduzenMEtin(string ID, string bfirma, string btell)
        {
            OleDbCommand Komut = new OleDbCommand("BARCODEDUZENMETIN", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@BARCODEFIRMA", OleDbType.Char);
            Komut.Parameters.Add("@BARCODETEL", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@BARCODEFIRMA"].Value = bfirma;
            Komut.Parameters["@BARCODETEL"].Value = btell;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void kampanyacentik(string ID, int kampanyacentik)
        {
            OleDbCommand Komut = new OleDbCommand("ADRESKAMPANYACENTIK", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KAMPANYA", OleDbType.Char);

            Komut.Parameters["@ID"].Value = ID;
            Komut.Parameters["@KAMPANYA"].Value = kampanyacentik;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void adresduzenkampanya(string subee, string ad, string soyad, string tel1, string tel2, string cep, string adres, DateTime tar, string semtad, int ssira, string mahad, int msira, string servis, string not, int kiptal, int isoran, int sorun, string sorunnot, int tekrar, int acil, string yeninot, int ucretsizz, int kampanya, int UCREDUR, DateTime islentarr, string islensaat, DateTime Ttarihh)
        {
            OleDbCommand Komut = new OleDbCommand("ADRESKAMPANYAKAYDETABC12", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@SUBE", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@IPTAL", OleDbType.Integer);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUNNOT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);
            Komut.Parameters.Add("@YENINOT", OleDbType.VarChar);
            Komut.Parameters.Add("@UCRETSIZ", OleDbType.Integer);
            Komut.Parameters.Add("@KAMPANYAGELEN", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@ISLENTAR", OleDbType.Date);
            Komut.Parameters.Add("@ISLENSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);

            Komut.Parameters["@SUBE"].Value = subee;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@TARIH"].Value = tar;
            Komut.Parameters["@SEMTAD"].Value = semtad;
            Komut.Parameters["@SRIRA"].Value = ssira;
            Komut.Parameters["@MAHAD"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@NOT"].Value = not;
            Komut.Parameters["@IPTAL"].Value = kiptal;
            Komut.Parameters["@ISORAN"].Value = isoran;
            Komut.Parameters["@SORUN"].Value = sorun;
            Komut.Parameters["@SORUNNOT"].Value = sorunnot;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@ACIL"].Value = acil;
            Komut.Parameters["@YENINOT"].Value = yeninot;
            Komut.Parameters["@UCRETSIZ"].Value = ucretsizz;
            Komut.Parameters["@KAMPANYAGELEN"].Value = kampanya;
            Komut.Parameters["@UCRETDURUM"].Value = UCREDUR;
            Komut.Parameters["@ISLENTAR"].Value = islentarr;
            Komut.Parameters["@ISLENSAAT"].Value = islensaat;
            Komut.Parameters["@TTARIH"].Value = Ttarihh;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void pazarlamaduzenle(int IDD, string kategorii, string firmaad, string yetkili, string tel1, string fax, string cep, string maill, string adress, string nott, string serviss, string semtt, int ssira, string mahad, int msira, string ekleyen, DateTime eklenentar)
        {
            OleDbCommand Komut = new OleDbCommand("PAZARLAMADUZENLEME", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@FIRMAAD", OleDbType.VarChar);
            Komut.Parameters.Add("@YETKILI", OleDbType.VarChar);
            Komut.Parameters.Add("@TEL1", OleDbType.VarChar);
            Komut.Parameters.Add("@FAX", OleDbType.VarChar);
            Komut.Parameters.Add("@CEP", OleDbType.VarChar);
            Komut.Parameters.Add("@MAIL", OleDbType.VarChar);
            Komut.Parameters.Add("@ADRES", OleDbType.VarChar);
            Komut.Parameters.Add("@NOTT", OleDbType.VarChar);
            Komut.Parameters.Add("@SERVIS", OleDbType.VarChar);
            Komut.Parameters.Add("@SEMT", OleDbType.VarChar);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHALLE", OleDbType.VarChar);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLENENTARIH", OleDbType.Date);

            Komut.Parameters["@ID"].Value = IDD;
            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@FIRMAAD"].Value = firmaad;
            Komut.Parameters["@YETKILI"].Value = yetkili;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@FAX"].Value = fax;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@MAIL"].Value = maill;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@NOTT"].Value = nott;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@SEMT"].Value = semtt;
            Komut.Parameters["@SSIRA"].Value = ssira;
            Komut.Parameters["@MAHALLE"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKLENENTARIH"].Value = eklenentar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void pazarlamakaydet(string kategorii, string firmaad, string yetkili, string tel1, string fax, string cep, string maill, string adress, string nott, string serviss, string semtt, int ssira, string mahad, int msira, string ekleyen, DateTime eklenentar)
        {
            OleDbCommand Komut = new OleDbCommand("PAZARLAMAKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KATEGORI", OleDbType.VarChar);
            Komut.Parameters.Add("@FIRMAAD", OleDbType.VarChar);
            Komut.Parameters.Add("@YETKILI", OleDbType.VarChar);
            Komut.Parameters.Add("@TEL1", OleDbType.VarChar);
            Komut.Parameters.Add("@FAX", OleDbType.VarChar);
            Komut.Parameters.Add("@CEP", OleDbType.VarChar);
            Komut.Parameters.Add("@MAIL", OleDbType.VarChar);
            Komut.Parameters.Add("@ADRES", OleDbType.VarChar);
            Komut.Parameters.Add("@NOTT", OleDbType.VarChar);
            Komut.Parameters.Add("@SERVIS", OleDbType.VarChar);
            Komut.Parameters.Add("@SEMT", OleDbType.VarChar);
            Komut.Parameters.Add("@SSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHALLE", OleDbType.VarChar);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@EKLEYEN", OleDbType.VarChar);
            Komut.Parameters.Add("@EKLENENTARIH", OleDbType.Date);

            Komut.Parameters["@KATEGORI"].Value = kategorii;
            Komut.Parameters["@FIRMAAD"].Value = firmaad;
            Komut.Parameters["@YETKILI"].Value = yetkili;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@FAX"].Value = fax;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@MAIL"].Value = maill;
            Komut.Parameters["@ADRES"].Value = adress;
            Komut.Parameters["@NOTT"].Value = nott;
            Komut.Parameters["@SERVIS"].Value = serviss;
            Komut.Parameters["@SEMT"].Value = semtt;
            Komut.Parameters["@SSIRA"].Value = ssira;
            Komut.Parameters["@MAHALLE"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@EKLEYEN"].Value = ekleyen;
            Komut.Parameters["@EKLENENTARIH"].Value = eklenentar;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void pazarlamakategorikaydet(string kategoriis)
        {
            OleDbCommand Komut = new OleDbCommand("PAZARLAMAKATKAYDET", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@KAT", OleDbType.VarChar);

            Komut.Parameters["@KAT"].Value = kategoriis;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void teladreskay(string sube, string ad, string soyad, string tel1, string tel2, string cep, string adres, DateTime tar, string semtad, int ssira, string mahad, int msira, string servis, string not, int isoran, int sorun, string sorunnot, int tekrar, int acil, DateTime islentar, string islensaat, string servis2, string listeislem, DateTime teslimtarih, int Ssiraiki, int Ssirauc)
        {
            OleDbCommand Komut = new OleDbCommand("TELADRESKAYDETABCDE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@SUBE", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUNNOT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);
            Komut.Parameters.Add("@ISLENTAR", OleDbType.Date);
            Komut.Parameters.Add("@ISLENSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@LISTEISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);

            Komut.Parameters["@SUBE"].Value = sube;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@TARIH"].Value = tar;
            Komut.Parameters["@SEMTAD"].Value = semtad;
            Komut.Parameters["@SRIRA"].Value = ssira;
            Komut.Parameters["@MAHAD"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@NOT"].Value = not;
            Komut.Parameters["@ISORAN"].Value = isoran;
            Komut.Parameters["@SORUN"].Value = sorun;
            Komut.Parameters["@SORUNNOT"].Value = sorunnot;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@ACIL"].Value = acil;
            Komut.Parameters["@ISLENTAR"].Value = islentar;
            Komut.Parameters["@ISLENSAAT"].Value = islensaat;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@LISTEISLEM"].Value = listeislem;
            Komut.Parameters["@TTARIH"].Value = teslimtarih;
            Komut.Parameters["@SSIRAIKI"].Value = Ssiraiki;
            Komut.Parameters["@SSIRAUC"].Value = Ssirauc;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public void gelentelefonkaydet(DateTime TARIHH, string SAATT, string TELL, int DURUMM, string rasgelee)
        {
            OleDbCommand Komut = new OleDbCommand("GELENTELKAYDETA", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEL", OleDbType.Char);
            Komut.Parameters.Add("@DURUM", OleDbType.Integer);
            Komut.Parameters.Add("@RASGELE", OleDbType.Char);

            Komut.Parameters["@TARIH"].Value = TARIHH;
            Komut.Parameters["@SAAT"].Value = SAATT;
            Komut.Parameters["@TEL"].Value = TELL;
            Komut.Parameters["@DURUM"].Value = DURUMM;
            Komut.Parameters["@RASGELE"].Value = rasgelee;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        public DataView pazarlamafirmaara(string eser)
        {

            string Sql = "SELECT * FROM PAZARLAMA WHERE  FIRMAAD  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
            + eser + "'" + "+" + "'" + "%" + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);

            return DW;
        }
        public DataView pazarlamafirmaARATEL1(string tell)
        {

            string Sql = "SELECT * FROM PAZARLAMA WHERE  TEL1  LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
            + tell + "'" + "+" + "'" + "%" + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);

            return DW;
        }
        public DataView pazarlamafirmaaraCEP(string cepp)
        {
            string Sql = "SELECT * FROM PAZARLAMA WHERE CEP LIKE " + "+" + "'" + "%" + "'" + "+" + "'"
               + cepp + "'" + "+" + "'" + "%" + "'";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);

            return DW;
        }
        public DataView islemgorenlerlistesi()
        {
            string Sql = "SELECT * FROM MUSTERI WHERE ENVANTERISLEM =  " + "'İŞLEM GÖRÜYOR'" + "";
            Adapter = new OleDbDataAdapter(Sql, conn);
            TableCombo = new DataTable();
            Adapter.Fill(TableCombo);
            DW = new DataView(TableCombo);
            return DW;
        }
        public void adreskay(string sube, string ad, string soyad, string tel1, string tel2, string cep, string adres, DateTime tar, string semtad, int ssira, string mahad, int msira, string servis, string not, int isoran, int sorun, string sorunnot, int tekrar, int acil, DateTime islentar, string islensaat, string esnaf, int esnafid, int esnafidm, int ucretsizz, string esnafftel, int esnandurumm, int paradurumu, int indurozel, int ozelnoo, int internettt, string servis2, string listeislem, int antii, int normalanti, DateTime ttarih, int yyikama, string adresnerdengeldii, int ekadress, string ekadresalann, int patdurumm, int acilnott1, int bayramson, int sssiraiki, int sssirauc, int Dakikaa)
        {
            OleDbCommand Komut = new OleDbCommand("ADRESKAYDET1234567891012", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@SUBE", OleDbType.Char);
            Komut.Parameters.Add("@AD", OleDbType.Char);
            Komut.Parameters.Add("@SOYAD", OleDbType.Char);
            Komut.Parameters.Add("@TEL1", OleDbType.Char);
            Komut.Parameters.Add("@TEL2", OleDbType.Char);
            Komut.Parameters.Add("@CEP", OleDbType.Char);
            Komut.Parameters.Add("@ADRES", OleDbType.Char);
            Komut.Parameters.Add("@TARIH", OleDbType.Date);
            Komut.Parameters.Add("@SEMTAD", OleDbType.Char);
            Komut.Parameters.Add("@SRIRA", OleDbType.Integer);
            Komut.Parameters.Add("@MAHAD", OleDbType.Char);
            Komut.Parameters.Add("@MSIRA", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS", OleDbType.Char);
            Komut.Parameters.Add("@NOT", OleDbType.VarChar);
            Komut.Parameters.Add("@ISORAN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUN", OleDbType.Integer);
            Komut.Parameters.Add("@SORUNNOT", OleDbType.VarChar);
            Komut.Parameters.Add("@TEKRAR", OleDbType.Integer);
            Komut.Parameters.Add("@ACIL", OleDbType.Integer);
            Komut.Parameters.Add("@ISLENTAR", OleDbType.Date);
            Komut.Parameters.Add("@ISLENSAAT", OleDbType.VarChar);
            Komut.Parameters.Add("@ESNAF", OleDbType.VarChar);
            Komut.Parameters.Add("@ESNAFID", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFIDM", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETSIZ", OleDbType.Integer);
            Komut.Parameters.Add("@ESNAFTEL", OleDbType.Char);
            Komut.Parameters.Add("@ESDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@UCRETDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@INDIRIMDUR", OleDbType.Integer);
            Komut.Parameters.Add("@OZELNO", OleDbType.Integer);
            Komut.Parameters.Add("@INTERNET", OleDbType.Integer);
            Komut.Parameters.Add("@SERVIS2", OleDbType.Char);
            Komut.Parameters.Add("@LISTEISLEM", OleDbType.VarChar);
            Komut.Parameters.Add("@ANTI", OleDbType.Integer);
            Komut.Parameters.Add("@NORMALANTI", OleDbType.Integer);
            Komut.Parameters.Add("@TTARIH", OleDbType.Date);
            Komut.Parameters.Add("@YERINDEYIKAMA", OleDbType.Integer);
            Komut.Parameters.Add("@ADRESNERDENGELDI", OleDbType.Char);
            Komut.Parameters.Add("@EKADRES", OleDbType.Integer);
            Komut.Parameters.Add("@EKADRESALAN", OleDbType.Char);
            Komut.Parameters.Add("@PATDURUM", OleDbType.Integer);
            Komut.Parameters.Add("@ACILNOT1", OleDbType.Integer);
            Komut.Parameters.Add("@BAYRAMDANSONRA", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAIKI", OleDbType.Integer);
            Komut.Parameters.Add("@SSIRAUC", OleDbType.Integer);
            Komut.Parameters.Add("@DAKIKA", OleDbType.Integer);

            Komut.Parameters["@SUBE"].Value = sube;
            Komut.Parameters["@AD"].Value = ad;
            Komut.Parameters["@SOYAD"].Value = soyad;
            Komut.Parameters["@TEL1"].Value = tel1;
            Komut.Parameters["@TEL2"].Value = tel2;
            Komut.Parameters["@CEP"].Value = cep;
            Komut.Parameters["@ADRES"].Value = adres;
            Komut.Parameters["@TARIH"].Value = tar;
            Komut.Parameters["@SEMTAD"].Value = semtad;
            Komut.Parameters["@SRIRA"].Value = ssira;
            Komut.Parameters["@MAHAD"].Value = mahad;
            Komut.Parameters["@MSIRA"].Value = msira;
            Komut.Parameters["@SERVIS"].Value = servis;
            Komut.Parameters["@NOT"].Value = not;
            Komut.Parameters["@ISORAN"].Value = isoran;
            Komut.Parameters["@SORUN"].Value = sorun;
            Komut.Parameters["@SORUNNOT"].Value = sorunnot;
            Komut.Parameters["@TEKRAR"].Value = tekrar;
            Komut.Parameters["@ACIL"].Value = acil;
            Komut.Parameters["@ISLENTAR"].Value = islentar;
            Komut.Parameters["@ISLENSAAT"].Value = islensaat;
            Komut.Parameters["@ESNAF"].Value = esnaf;
            Komut.Parameters["@ESNAFID"].Value = esnafid;
            Komut.Parameters["@ESNAFIDM"].Value = esnafidm;
            Komut.Parameters["@UCRETSIZ"].Value = ucretsizz;
            Komut.Parameters["@ESNAFTEL"].Value = esnafftel;
            Komut.Parameters["@ESDURUM"].Value = esnandurumm;
            Komut.Parameters["@UCRETDURUM"].Value = paradurumu;
            Komut.Parameters["@INDIRIMDUR"].Value = indurozel;
            Komut.Parameters["@OZELNO"].Value = ozelnoo;
            Komut.Parameters["@INTERNET"].Value = internettt;
            Komut.Parameters["@SERVIS2"].Value = servis2;
            Komut.Parameters["@LISTEISLEM"].Value = listeislem;
            Komut.Parameters["@ANTI"].Value = antii;
            Komut.Parameters["@NORMALANTI"].Value = normalanti;
            Komut.Parameters["@TTARIH"].Value = ttarih;
            Komut.Parameters["@YERINDEYIKAMA"].Value = yyikama;
            Komut.Parameters["@ADRESNERDENGELDI"].Value = adresnerdengeldii;
            Komut.Parameters["@EKADRES"].Value = ekadress;
            Komut.Parameters["@EKADRESALAN"].Value = ekadresalann;
            Komut.Parameters["@PATDURUM"].Value = patdurumm;
            Komut.Parameters["@ACILNOT1"].Value = acilnott1;
            Komut.Parameters["@BAYRAMDANSONRA"].Value = bayramson;
            Komut.Parameters["@SSIRAIKI"].Value = sssiraiki;
            Komut.Parameters["@SSIRAUC"].Value = sssirauc;
            Komut.Parameters["@DAKIKA"].Value = Dakikaa;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }












        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // SistemKontrol
            // 
            this.ClientSize = new System.Drawing.Size(697, 404);
            this.Name = "SistemKontrol";
            this.Load += new System.EventHandler(this.SistemKontrol_Load);
            this.ResumeLayout(false);

        }

        private void SistemKontrol_Load(object sender, EventArgs e)
        {

        }


    }



}

