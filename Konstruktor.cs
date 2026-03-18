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
	    //Konstruktor nadpisujacy
	    public Osoba(){
	    	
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
	public class Student : Osoba
	{
		//Zmienne
	    private int rok;
	    private int grupa;
	    private int nrIndeksu;
	    //Definicja Listy
	    private List<Ocena> oceny = new List<Ocena>();
		//Konstruktor przypisujący zawartość
	    public Student(string imie, string nazwisko, string dataUrodzenia, int rok, int grupa, int nrIndeksu) : base(imie, nazwisko, dataUrodzenia)
	    {
	    	this.imie=imie;
	    	this.nazwisko=nazwisko;
	    	this.dataUrodzenia=dataUrodzenia;
	        this.rok = rok;
	        this.grupa = grupa;
	        this.nrIndeksu = nrIndeksu;
	    }
	    //Konstruktor  nadpisujący
	    public Student()
	    {
	       
	    }
	    //Metoda dodająca oceny do listy
	   	public void DodajOcene(string nazwaPrzedmiotu, string data, double wartosc)
        {
            oceny.Add(new Ocena(nazwaPrzedmiotu, data, wartosc));
        }
	   	//Metoda wypisująca wszystkie oceny z listy
	    public void WypiszOceny()
	    {
	        Console.WriteLine("Oceny studenta:");
	        //Petla wypisująca oceny
	         foreach (var ocena in oceny) 
	         {
				Console.WriteLine("------Oceny ---");
		        Console.WriteLine("Nazwa Przedmiotu: {0}", ocena.nazwaPrzedmiotu);
		        Console.WriteLine("Data: {0}", ocena.data);
		        Console.WriteLine("Ocena : {0}", ocena.wartosc);
	         }
	    }
	    //Metoda wypisująca oceny z listy po podanym nazwie przedmiotu
		public void WypiszOceny(string nazwaPrzedmiotu)
		{
		    Console.WriteLine("Oceny studenta  z przedmiotu {0}:", nazwaPrzedmiotu);
		    foreach (var ocena in oceny)
		    {
		        if (ocena.nazwaPrzedmiotu == nazwaPrzedmiotu)
		        {
		        	//Petla wypisująca ppodane oceny
		            foreach (var oc in oceny) 
			        {
						Console.WriteLine("------Oceny ---");
				        Console.WriteLine("Nazwa Przedmiotu: {0}", oc.nazwaPrzedmiotu);
				        Console.WriteLine("Data: {0}", oc.data);
				        Console.WriteLine("Ocena : {0}", oc.wartosc);
		       		}
		        }
		    }
		}
		//Metoda usuwająca oceny o podanych parametrach
		public void UsunOcene(string nazwaPrzedmiotu, string data, double wartosc)
		{
			for(int i = 0; i < oceny.ToArray().Length; i++)
			{
				if(oceny[i].nazwaPrzedmiotu == nazwaPrzedmiotu && oceny[i].data == data && oceny[i].wartosc == wartosc)
				{
					oceny.RemoveAt(i);
				}
			}
		}//Metoda, która usuwa wszystkie oceny
        public void UsunOceny()
        {
            oceny.Clear();
        }
        //Metoda uzuwa przedmiot o podanej nazwie
        public void UsunOceny(string nazwaPrzedmiotu)
        {
            List<Ocena> oc=new List<Ocena>();
            foreach(var ocena in oceny)
            {
                if(ocena.nazwaPrzedmiotu==nazwaPrzedmiotu)
                {
                    oc.Add(ocena);
                }
            }
            foreach(var oc2 in oc)
            {
                oceny.Remove(oc2);
            }
        }
		//Metoda wypisująca dane studenta + ocena
	    public override void WypiszInfo()
	    {
	    	base.WypiszInfo();
	        Console.WriteLine("------Dane Studenta---");
	        Console.WriteLine("Rok: {0}", rok);
	        Console.WriteLine("Grupa: {0}", grupa);
	        Console.WriteLine("Numer indeksu: {0}", nrIndeksu);
	        foreach (var oc in oceny) 
	        {
				Console.WriteLine("------Oceny ---");
		        Console.WriteLine("Nazwa Przedmiotu: {0}", oc.nazwaPrzedmiotu);
		        Console.WriteLine("Data: {0}", oc.data);
		        Console.WriteLine("Ocena : {0}", oc.wartosc);
	        }
	        Console.WriteLine("---------------------------------------------------------------------------------------------------------------");
	    }
	}
	//Klasa ocena zależna od klasy student
	public class Ocena: Student
	{
		public string nazwaPrzedmiotu;
	    public string data;
	    public double wartosc;
		//Konstruktor przypisujący 
	    public Ocena(string nazwaPrzedmiotu,string data, double wartosc)
	    {
	        this.nazwaPrzedmiotu = nazwaPrzedmiotu;
	        this.data = data;
	        this.wartosc = wartosc;
	    }
		//Metoda wypisujący dane
	    public override void WypiszInfo()
	    {
	       Console.WriteLine("------Oceny ---");
	        Console.WriteLine("Nazwa Przedmiotu: {0}", nazwaPrzedmiotu);
	        Console.WriteLine("Data: {0}", data);
	        Console.WriteLine("Ocena : {0}", wartosc);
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
			Osoba o = new Osoba("Adam","Miś","20.03.1980");
			Osoba o2 = new Student("Michał","Kot","13.04.1990",2,1,12345);
			Osoba o3 = new Pilkarz("Mateusz","Żbik","10.08.1986", "obrońca","FC Czestochowa");
			
			o.WypiszInfo();
			o2.WypiszInfo();
			o3.WypiszInfo();
			
			Student s=new Student("Krzysztof","Jeż","22.12.1990",2,5,54321);
			Pilkarz p=new Pilkarz("Piotr","Kos","14.09.1984","napastnik","FC Politechnika");
			
			s.WypiszInfo();
			p.WypiszInfo();
			
			((Pilkarz)o3).StrzelGola();
			p.StrzelGola();
			p.StrzelGola();
			
			o3.WypiszInfo();
			p.WypiszInfo();
			//Test 2
			((Student)o2).DodajOcene("PO","20.02.2011",5.0);
			((Student)o2).DodajOcene("Bazy Danych","20.02.2011",4.0);
			
			o2.WypiszInfo();
			
			s.DodajOcene("Baza danych","01.05.2011",5.0);
			s.DodajOcene("AWW","11.05.2011",5.0);
			s.DodajOcene("AWW","02.04.2011",4.5);
			
			s.WypiszInfo();
			
			s.UsunOcene("AWW","02.04.2011",4.5);
			
			s.WypiszInfo();
			
			s.DodajOcene("AWW","02.04.2011",4.5);
			s.UsunOceny("AWW");
			
			s.WypiszInfo();
			
			s.DodajOcene("AWW","02.04.2011",4.5);
			s.UsunOceny();
			
			s.WypiszInfo();
	        Console.WriteLine("Naciśnij dowolny klawisz, aby zakończyć...");
	        Console.ReadKey();
		}
	}

}
