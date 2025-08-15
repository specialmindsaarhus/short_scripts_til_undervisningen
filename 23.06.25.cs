using System;

class Elev {
    public string Navn;
    public int Alder;
    public string Klasse;

    public void Præsenter() {
        Console.WriteLine("Hej! Jeg hedder " + Navn + ", jeg er " + Alder + " år og går i " + Klasse + ".");
    }
}

class Program {
    static void Main() {
        Elev elev1 = new Elev();
        elev1.Navn = "Sofie";
        elev1.Alder = 15;
        elev1.Klasse = "9.B";

        elev1.Præsenter();
    }
}
