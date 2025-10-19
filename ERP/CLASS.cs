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
        public void Fabrikaekle(string kullaniciaddA)
        {
            OleDbCommand Komut = new OleDbCommand("FABRIKAEKLE", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@FABRIKAAD", OleDbType.Char);      

            Komut.Parameters["@FABRIKAAD"].Value = kullaniciaddA;           

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }

        public void kullaniyetkitanim(int idd, string sifree, int tamyet)
        {
            OleDbCommand Komut = new OleDbCommand("KULLANICITY", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@SIFRE", OleDbType.Char);
            Komut.Parameters.Add("@TAMYETKI", OleDbType.Integer);

            Komut.Parameters["@ID"].Value = idd;
            Komut.Parameters["@SIFRE"].Value = sifree;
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
        public DataView Fabrikagetir()
        {
            string Sql = "SELECT * FROM FABRIKA";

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
        public void Fabrikaguncelle(int IDDa, string resdurumad)
        {
            OleDbCommand Komut = new OleDbCommand("FABGUNa", conn);
            Komut.CommandType = CommandType.StoredProcedure;
            Komut.Parameters.Add("@ID", OleDbType.Integer);
            Komut.Parameters.Add("@FABAD", OleDbType.Char);

            Komut.Parameters["@ID"].Value = IDDa;
            Komut.Parameters["@FABAD"].Value = resdurumad;

            Komut.Connection.Open();
            Komut.ExecuteNonQuery();
            Komut.Connection.Close();
        }
        //**************************************************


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

