Console.WriteLine("Hello, World!");

//q1

double[] prices = { 25.5, 40.0, 33.75 };

Console.WriteLine(prices[1]);


//q2

int[,] shelfCopies = {
    { 3, 5 },
    { 1, 4 }
};

Console.WriteLine(shelfCopies[1, 0]);

//q3

PrintWelcomeMessage();

static void PrintWelcomeMessage()
{
    Console.WriteLine("Welcome to the Library!");
}


//q4

PrintBookTitle("Clean Code");
static void PrintBookTitle(string title) { 
    Console.WriteLine("Book title: " + title);
}


//q5 

int pages = 400;
AddBonusPages(pages);
Console.WriteLine(pages);
static void AddBonusPages(int pages) { 
    pages = pages + 50;
}
//whyyyy?? 
// لأن int من نوع Value Type.
//فلما بعتنا المتغير لل Method اتبعتت نسخة منه، وأي تغيير حصل على النسخة مش بيأثر على المتغير الأصلي



//q6
double[] price = { 25.5, 40.0 };
ApplyDiscount(price);
Console.WriteLine(price[0]);
static void ApplyDiscount(double[] price) { 
    price[0] = price[0] - 5;
}

//whyyyyy??
//لأن الـ Array من نوع Reference Type،
//فالـ Method بتتعامل مع نفس الـ Array الأصلية، وأي تعديل على عناصرها بيظهر بره الـ Method كمان.



//q7

int page = 400;
AddBonusPagesByRef(ref page);
Console.WriteLine(page);
static void AddBonusPagesByRef(ref int page) { 
    page = page + 50;
}
//whyyy?
//لأننا استخدمنا ref
//فالتعديل حصل على المتغير الأصلي نفسه، مش على نسخة منه، عشان كده القيمة اتغيرت من 400 إلى 450.

//q8

double[] pricess = { 25.5, 40.0 };
ReplaceArray(ref pricess);
Console.WriteLine(pricess.Length);
static void ReplaceArray(ref double[] pricess)
{
    pricess = new double[] { 10.0, 12.5, 15.0 };
}
//whhyyyyy???
//لأننا استخدمنا ref فقدرنا نغير الـ Array الأصلية ونستبدلها بـ Array جديدة فيها 3 عناصر، عشان كده الناتج 3


//q9

PrintBookInfo("manar");
PrintBookInfo("manarrrr", 500);
static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine("Book: " + title);
    Console.WriteLine("Pages: " + pages);
}


//q10!!!!

PrintBookInfo(pages: 500, title: "manarrrr");

static void PrintBookInfoo(string title, int pages = 500) {
    Console.WriteLine("Book: " + title);
    Console.WriteLine("Pages: " + pages);
}

/////