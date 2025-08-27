#include <iostream>
using namespace std;

bool isbinary(string number);
bool isOctate(string number);
bool ishexa(string number);
bool isdecimal(string number);

int power(int x, int y);
int count(string number);

string DecimalToBinary(string number);
string decimalToHexa(string number);
string decimalToOctate(string number);

string binaryToOctat(string number);
string binaryToHexa(string number);
string binaryToDecimal(string number);

string hexaToOctat(string number);
string hexaToBinary(string number);
string hexaToDecimal(string number);

string octateToHexa(string number);
string octateToBinary(string number);
string octateToDecimal(string number);

long long int convertStringToInt(string str);
string convertFromDecimal(string input, int base);
string covertInToDecimal(string input, int base);
string convertIntToString(long long int number);

string encryptText(string text, int base);
string decryptText(string text, int base);

void encryptionMainMenu();
void encryptionScreen();

void decryptMainMenu();
string decryptScreen();

void conversionScreen();
void conversionMainmenu();

void mainMenu();

main()
{
    system("cls");
    while (true)
    {
        int option;
        mainMenu();
        cin >> option;
        if (option == 1)
        {
            conversionScreen();
        }
        else if (option == 2)
        {
            encryptionScreen();
        }
        else if (option == 3)
        {
            decryptScreen();
        }
        else if (option == 4)
        {
            break;
        }
    }
}

bool isbinary(string number)
{

    for (int i = 0; number[i] != '\0'; i++)

    {
        if (number[i] != '1' && number[i] != '0')
        {
            return false;
        }
    }

    return true;
}
bool isdecimal(string number)
{
    for (int i = 0; number[i] != '\0'; i++)
    {
        if (number[i] < '0' || number[i] > '9')
        {
            return false;
        }
    }
    return true;
}
bool ishexa(string number)
{
    bool hasHexa = false;
    for (int i = 0; i < number.length(); i++)
    {
        if (!((number[i] >= '0' && number[i] <= '9') ||
              (number[i] >= 'A' && number[i] <= 'F') ||
              (number[i] >= 'a' && number[i] <= 'f')))
        {
            return false;
        }
    }
    for (int i = 0; i < number.length(); i++)
    {
        if ((number[i] >= 'A' && number[i] <= 'F') || (number[i] >= 'a' && number[i] <= 'f'))
        {
            hasHexa = true;
        }
    }
    return hasHexa;
}
bool isOctate(string number)
{
    for (int i = 0; number[i] != '\0'; i++)
    {
        if (number[i] <= '0' || number[i] > '7')
        {
            return false;
        }
    }
    return true;
}
int power(int x, int y)
{
    int number = 1;
    for (int i = 1; i <= y; i++)
    {
        number = number * x;
    }

    return number;
}
int count(string number)
{
    int y = 0;
    while (number[y] != '\0')
    {
        y++;
    }
    return y;
}
string stringReverse(string str)
{
    string result;
    int strLength = count(str);
    int x = strLength - 1;
    for (int i = 0; i < strLength; i++)
    {
        // result[x] = str[i];
        result += str[x];
        x--;
    }
    return result;
}

string binaryToDecimal(string number)
{
    int decimal = 0;
    int countlen = count(number);
    // for (int i = 0; number[i] != '\0'; i++)
    for (int i = 0; i < countlen; i++)

    {
        if (number[i] == '1')
        {
            decimal += power(2, countlen - 1 - i);
        }
    }
    return convertIntToString(decimal);
}
string binaryToHexa(string number)
{
    string decimal = binaryToDecimal(number);
    string hexa = decimalToHexa(decimal);
    return hexa;
}
string DecimalToBinary(string number)
{
    int decimal = convertStringToInt(number);
    string binary = "";
    if (decimal == 0)
    {
        return "0";
    }
    while (decimal > 0)
    {
        binary = char(decimal % 2 + '0') + binary;
        decimal /= 2;
    }
    return binary;
}
string decimalToHexa(string number)
{
    int decimal = convertStringToInt(number);
    if (decimal == 0)
    {
        return "0";
    }
    string hex = "";
    while (decimal > 0)
    {
        int remain = decimal % 16;
        if (remain < 10)
        {
            hex += (remain + '0');
        }
        else
        {
            hex += (remain - 10 + 'A');
        }
        decimal /= 16;
    }
    string realhex = stringReverse(hex);
    return realhex;
}
string decimalToOctate(string number)
{
    int octate = convertStringToInt(number);
    if (octate == 0)
    {
        return "0";
    }
    string octalNumber = "";
    int remain;
    while (octate > 0)
    {
        remain = octate % 8;
        octalNumber = convertIntToString(remain) + octalNumber;
        octate /= 8;
    }
    return octalNumber;
}
string binaryToOctat(string number)
{
    string num = binaryToDecimal(number);
    string octate = decimalToOctate(num);
    return octate;
}
string hexaToDecimal(string number)
{
    int decimal = 0;
    int length = count(number);
    for (int i = 0; i < length; i++)
    {
        char currentChar = number[i];
        int value;
        if (currentChar >= '0' && currentChar <= '9')
        {
            value = currentChar - '0';
        }
        else if (currentChar >= 'A' && currentChar <= 'F')
        {
            value = currentChar - 'A' + 10;
        }
        else if (currentChar >= 'a' && currentChar <= 'f')
        {
            value = currentChar - 'a' + 10;
        }
        else
        {
            return "Invalid ";
        }
        decimal = decimal * 16 + value;
    }
    return convertIntToString(decimal);
}
string hexaToBinary(string number)
{
    string num = hexaToDecimal(number);
    string binary = DecimalToBinary(num);
    return binary;
}
string hexaToOctat(string number)
{
    string decimal = hexaToDecimal(number);
    string octat = decimalToOctate(decimal);
    return octat;
}
string octateToDecimal(string number)
{
    int decimal = 0;
    int length = count(number);
    for (int i = 0; i < length; i++)
    {
        char digit = number[length - 1 - i];
        if (digit < '0' || digit > '7')
        {
            return "Invalid ";
        }
        int value = digit - '0';
        decimal += value * power(8, i);
    }
    string finalDecimal = convertIntToString(decimal);
    return finalDecimal;
}
string octateToBinary(string number)
{
    string decimal = octateToDecimal(number);
    string binary = DecimalToBinary(decimal);
    return binary;
}
string octateToHexa(string number)
{
    string decimal = octateToDecimal(number);
    string hexa = decimalToHexa(decimal);
    return hexa;
}

long long int convertStringToInt(string str)
{
    long long int integer = 0;
    long long int power = 1;
    int strLength = count(str);

    for (int i = strLength - 1; i >= 0; i--)
    {
        int digit = str[i] - '0';
        integer = integer + (digit * power);
        power = power * 10;
    }
    return integer;
}

string convertFromDecimal(string input, int base)
{
    string convertedResult = "";
    long long int decimal = convertStringToInt(input);

    if (decimal == 0)
    {
        convertedResult = "0";
    }
    else if (decimal < 0)
    {
        convertedResult = "Input value is out of range!.";
    }
    while (decimal > 0)
    {
        int rem = decimal % base;
        decimal = decimal / base;
        if (rem < 10)
        {
            convertedResult = convertIntToString(rem) + convertedResult;
        }
        else if (rem == 10)
        {
            convertedResult = "A" + convertedResult;
        }
        else if (rem == 11)
        {
            convertedResult = "B" + convertedResult;
        }
        else if (rem == 12)
        {
            convertedResult = "C" + convertedResult;
        }
        else if (rem == 13)
        {
            convertedResult = "D" + convertedResult;
        }
        else if (rem == 14)
        {
            convertedResult = "E" + convertedResult;
        }
        else if (rem == 15)
        {
            convertedResult = "F" + convertedResult;
        }
    }
    return convertedResult;
}
string covertInToDecimal(string input, int base)
{
    long long int decimal = 0;
    long long int powerValue = 1;
    int inputLength = count(input);

    for (int i = inputLength - 1; i >= 0; i = i - 1)
    {
        int digit = 0;

        if (input[i] >= '0' && input[i] <= '9')
        {
            digit = input[i] - '0';
        }
        else if (input[i] >= 'A' && input[i] <= 'F')
        {
            digit = input[i] - ('A' - 10);
        }
        else if (input[i] >= 'a' && input[i] <= 'f')
        {
            digit = input[i] - ('a' - 10);
        }
        decimal = decimal + digit * powerValue;
        powerValue = powerValue * base;
    }
    string result = convertIntToString(decimal);
    return result;
}

string convertIntToString(long long int number)
{
    string result = "";
    if (number == 0)
    {
        return "0";
    }
    while (number > 0)
    {
        int remainder = number % 10;
        number /= 10;

        char digit = '0' + remainder;
        result = digit + result;
    }
    return result;
}

string encryptText(string text, int base)
{
    string encryptedText = "";
    for (int i = 0; i < count(text); i++)
    {
        int asciiValue = text[i];
        string asciiStr = convertIntToString(asciiValue);
        string encodedChar = convertFromDecimal(asciiStr, base);
        encryptedText += encodedChar + " ";
    }
    return encryptedText;
}

void mainMenu()
{
    cout << "Enter one of the following options : " << endl;
    cout << "1.Number Conversion. " << endl;
    cout << "2.Encryption " << endl;
    cout << "3.Decryption " << endl;
    cout << "4.Exit " << endl;
    cout<<"______________________________________________________________________"<<endl;
}
void encryptionMainMenu()
{
    cout << "Enter one of the following options in which you want to encrypt your data : " << endl;
    cout << "1.Binary " << endl;
    cout << "2.Decimal " << endl;
    cout << "3.Hexa_Decimal " << endl;
    cout << "4.Ocate_Number " << endl;
    cout << "5.Exit " << endl;
    cout<<"________________________________________________________"<<endl;
}
void encryptionScreen()
{
    system("cls");
    int option;
    string input;
    while (true)
    {
        encryptionMainMenu();
        cin >> option;
        if (option == 5)
        {
            break;
        }
        if (option >= 1 && option <= 4)
        {

            cout << "Enter the text to encrypt : ";
            cin.ignore();
            getline(cin, input);

            int base = 0;
            string baseName = "0";
            if (option == 1)
            {
                base = 2;
                baseName = "Binary";
            }
            else if (option == 2)
            {
                base = 10;
                baseName = "Decimal";
            }
            else if (option == 3)
            {
                base = 16;
                baseName = "Hexadecimal";
            }
            else if (option == 4)
            {
                base = 8;
                baseName = "Octal";
            }

            string encryptedText = encryptText(input, base);
            cout << "Your encrypted text is : " << encryptedText << endl;
        }
        else
        {
            cout << "Invalid " << endl;
        }
    }
}
void decryptMainMenu()
{
    cout << "Enter notation of encrypted data  : " << endl;
    cout << "1.Binary " << endl;
    cout << "2.Decimal " << endl;
    cout << "3.Hexa_Decimal " << endl;
    cout << "4.Ocate_Number " << endl;
    cout << "5.Exit " << endl;
    cout<<"______________________________________________________________"<<endl;
}
string decryptScreen()
{
    system("cls");
    int option;
    int base;
    string text;
    while (true)
    {
        
        decryptMainMenu();
        cin >> option;
        if (option == 5)
        {
            break;
        }
        if (option >= 1 && option <= 4)
        {
            cout << "Enter your text : ";
            cin.ignore();
            getline(cin, text);
            if (option == 1)
            {
                text = "binary";
                base = 2;
            }
            else if (option == 2)
            {
                text = "decimal";
                base = 10;
            }
            else if (option == 3)
            {
                text = "Hexadecimal";
                base = 16;
            }
            else if (option == 4)
            {
                text = "Octate";
                base = 8;
            }

            string decText = decryptText(text, base);
            cout << "Your encrypted text is : " << decText << endl;
        }
        else
        {
            cout << "Invalid " << endl;
        }
    }
}
string decryptText(string text, int base)
{
    string decryptedText = "";
    string currentChar = "";
    if (base == 2)
    {
        for (int i = 0; i < count(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 7 == 0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar =asciiValue;
                decryptedText += decodedChar;
                currentChar="";
            }
        }
    }
    else if (base == 8)
    {
        for (int i = 0; i < count(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 8==0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar =(char) asciiValue;
                decryptedText += decodedChar;
                currentChar="";
            }
        }
    }
    else if (base == 10)
    {
        for (int i = 0; i < count(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 10==0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar =(char) asciiValue;
                decryptedText +=decodedChar;
                currentChar="";
            }
        }
    }
    else if (base == 16)
    {
        for (int i = 0; i < count(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 2 == 0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar =(char) asciiValue;
                decryptedText += decodedChar;
                currentChar="";
            }
        }
    }
    return decryptedText;
}

void conversionMainmenu()
{
    cout << "Enter one of the folowing option in which you entered a number of respective notation : " << endl;
    cout << "1.Binary " << endl;
    cout << "2.Decimal " << endl;
    cout << "3.Hexa_Decimal " << endl;
    cout << "4.Ocate_Number " << endl;
    cout << "5.Exit " << endl;
    cout<<"______________________________________________________________________"<<endl;
}
void conversionScreen()
{
    system("cls");
    int option;
    while (true)
    {
        conversionMainmenu();
        cin >> option;
        if (option == 1)
        {
            string binary;
            cout << "Enter a number in binary : ";
            cin >> binary;
            if (isbinary(binary))
            {
                string decimal = binaryToDecimal(binary);
                string octate = binaryToOctat(binary);
                string hexa = binaryToHexa(binary);
                cout << "Hexa_Decimal : " << hexa << endl;
                cout << "Decimal : " << decimal << endl;
                cout << "Octate : " << octate << endl;
                cout<<"__________________________________________________________________"<<endl;
            }
            else
            {
                cout << "Wrong binary number : " << binary << endl;
            }
        }
        else if (option == 2)
        {
            string decimal;
            cout << "Enter a number: ";
            cin >> decimal;
            if (isdecimal(decimal))
            {
                string binary = DecimalToBinary(decimal);
                string octate = decimalToOctate(decimal);
                string hexa = decimalToHexa(decimal);
                cout << "Binary : " << binary << endl;
                cout << "Octate : " << octate << endl;
                cout << "Hexa decimal : " << hexa << endl;
                cout<<"____________________________________________"<<endl;
            }
            else
            {
                cout << "Invalid input : " << decimal << endl;
            }
        }
        else if (option == 3)
        {
            string hexa;
            cout << "Enter a number : ";
            cin >> hexa;
            if (ishexa(hexa))
            {
                string binary = hexaToBinary(hexa);
                string deci = hexaToDecimal(hexa);
                string ocate = hexaToOctat(hexa);
                cout << "Binary : " << binary << endl;
                cout << "Octate : " << ocate << endl;
                cout << "Decimal : " << deci << endl;
                cout<<"____________________________________________________________"<<endl;
            }
            else
            {
                cout << "Invalid input : " << hexa << endl;
            }
        }
        else if (option == 4)
        {
            string octat;
            cout << "Enter a number : ";
            cin >> octat;
            if (isOctate(octat))
            {
                string binary = octateToBinary(octat);
                string deci = octateToDecimal(octat);
                string hexa = octateToHexa(octat);
                cout << "Binary : " << binary << endl;
                cout << "HexaDecimal : " << hexa << endl;
                cout << "Decimal : " << deci << endl;
                cout<<"____________________________________________________"<<endl;
            }
            else
            {
                cout << "Invalid input : " << octat << endl;
            }
        }
        else if (option == 5)
        {
            break;
        }
        else
        {
            cout << "Invalid input " << option << endl;
        }
    }
}