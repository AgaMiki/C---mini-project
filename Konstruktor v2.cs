/*
 * Created by SharpDevelop.
 * User: agata
 * Date: 17.04.2024
 * Time: 16:33
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
namespace CSW
{
	public class Osoba //Klasa Osoby
	{
		//Zmienne 
	    protected string imie;
	    protected string nazwisko;
	    protected string dataUrodzenia;
	    //Konstruktor przypisujący
	    public Osoba(string imie, string nazwisko, string dataUrodzenia)
	    {
	        this.imie = imie;
	        this.nazwisko = nazwisko;
	        this.dataUrodzenia = dataUrodzenia;
	    }
	    //Metoda wypisująca informacje wirtualna
	    public virtual void WypiszInfo()
	    {
	    	Console.WriteLine("------Dane Osoba---");
	    	Console.WriteLine("Imię osoby : {0}",imie);
	    	Console.WriteLine("Nazwisko osoby : {0}",nazwisko);
	    	Console.WriteLine("Data Urodzenia osoby : {0}",dataUrodzenia);
	    	Console.WriteLine();
	    }
	}
	
	
	
	
	public class Student : Osoba //Klasa Student
	{
		//Zmienne
	    private int rok;
	    private int grupa;
	    private int nrIndeksu;
	    //Konstruktor przypisujący
	    public Student(string imie, string nazwisko, string dataUrodzenia, int rok, int grupa, int nrIndeksu): base(imie, nazwisko, dataUrodzenia)
	    {
	        this.rok = rok;
	        this.grupa = grupa;
	        this.nrIndeksu = nrIndeksu;
	    }
	    //Metoda wypisująca informacje z metody głownej oraz obecnej
	    public override void WypiszInfo()
	    {
	        base.WypiszInfo();
	      	Console.WriteLine("------Dane Studenta---");
	    	Console.WriteLine("Rok studenta : {0}",rok);
	    	Console.WriteLine("Grupa studenta : {0}",grupa);
	    	Console.WriteLine("Numer Indeksu studenta : {0}",nrIndeksu);
	    	Console.WriteLine();
	    }
	     private List<Ocena> oceny = new List<Ocena>();

	}
	public class Ocena:Student
    {
		private string NazwaPrzedmiotu;
		private int OcenaStudenta;
		private double Wartosc;
        public Ocena(string nazwaPrzedmiotu, int ocenaStudenta)
        {
            NazwaPrzedmiotu = nazwaPrzedmiotu;
            OcenaStudenta = ocenaStudenta;
        }
    }
	
	
	
	
	
	
	public class Pilkarz : Osoba// Klasa Piłkarz
	{
		//Zmienne
	    private string pozycja;
	    private string klub;
	    private int liczbaGoli;
	    //Konstruktor przypisujący
	    public Pilkarz(string imie, string nazwisko, string dataUrodzenia, string pozycja, string klub): base(imie, nazwisko, dataUrodzenia)
	    {
	        this.pozycja = pozycja;
	        this.klub = klub;
	        this.liczbaGoli = 0;
	    }
		//Metoda wypisująca
	    public override void WypiszInfo()
	    {
	        base.WypiszInfo();
	      	Console.WriteLine("------Dane Piłkarza---");
	    	Console.WriteLine("Pozycja piłkarza: {0}",pozycja);
	    	Console.WriteLine("Klub piłkarza : {0}",klub);
	    	Console.WriteLine("Liczba goli piłkarza : {0}",liczbaGoli);
	    	Console.WriteLine();
	   }
	    //Metoda dodająca 1 do wyniku
	   public void StrzelGola()
	    {
	        liczbaGoli++;
	    }
	}
	class Program
	{
		public static void Main(string[] args)
		{
			//Test
			Osoba o = new Osoba("Adam", "Miś", "20.03.1980");
	        Osoba o2 = new Student("Michał", "Kot", "13.04.1990", 2, 1, 12345);
	        Osoba o3 = new Pilkarz("Mateusz", "Żbik", "10.08.1986", "obrońca", "FC Częstochowa");
	       
	        o.WypiszInfo();
	        o2.WypiszInfo();
	        o3.WypiszInfo();
	
	        Student s = new Student("Krzysztof", "Jeż", "22.12.1990", 2, 5, 54321);
	        Pilkarz p = new Pilkarz("Piotr", "Kos", "14.09.1984", "napastnik", "FC Politechnika");
	        
	        s.WypiszInfo();
	        p.WypiszInfo();
	
	        ((Pilkarz)o3).StrzelGola();
	        p.StrzelGola();
	        p.StrzelGola();
	        o3.WypiszInfo();
	        p.WypiszInfo();
	
	        Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
	        Console.ReadKey();
		}
	}
}