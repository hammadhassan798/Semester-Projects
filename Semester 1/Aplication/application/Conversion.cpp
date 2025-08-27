#include <iostream>
#include <conio.h>
using namespace std;

string convertFromDecimal(string, int);
string covertInToDecimal(string, int);
string encryptText(string, int);
string decryptText(string, int);
string convertIntToString(long long int);
long long int convertStringToInt(string);
string stringReverse(string);
int stringLength(string);
bool validateInput(string, string);

main()
{
menu:
    system("cls");
    cout << "\e[0;32m";
    cout << "\n(Main Menu)" << endl;
    cout << "\e[0;32m";
    cout << "\e[0;37m";
    cout << "\n\t1) Convert Number Systems";
    cout << "\n\t2) Encryption of Text";
    cout << "\n\t3) Decryption of Text";
    cout << "\n\t4) Exit" << endl<<endl;
    cout << "\e[0;37m";
    cout << "\e[0;32m";
    cout << "Your option: ";
    cout << "\e[0;32m";
    string optionn;
    cout << "\e[0;37m";
    cin >> optionn;
    cout << "\e[0;37m";
    if (optionn == "1")
    {
        string input;
        cout << "\e[0;32m";
        cout << "\n\nSelect the number system of input.";
        cout << "\e[0;32m";
        cout << "\e[0;37m";
        cout << "\n\n\t1) Binary Number";
        cout << "\n\t2) Octal Number";
        cout << "\n\t3) Decimal Number";
        cout << "\n\t4) Hexadecimal Number" << endl;
        cout << "\e[0;37m";
        cout << "\e[0;32m";
        cout << "\nYour option: ";
        cout << "\e[0;32m";
        string secondChoice;
        cout << "\e[0;37m";
        cin >> secondChoice;
        cout << "\e[0;37m";
        cout << endl;
        if (secondChoice == "1")
        {
            string characterSet = "01";
            string input;
            cout << "\e[0;32m";
            cout << "Enter a binary number: ";
            cout << "\e[0;32m";
            cout << "\e[0;37m";
            cin >> input;
            cout << "\e[0;37m";
            if (validateInput(input, characterSet))
            {
                string decimal = covertInToDecimal(input, 2);
                string octal = convertFromDecimal(decimal, 8);
                string hex = convertFromDecimal(decimal, 16);
                cout << "\e[0;37m";
                cout << "   Number in octal: " << octal << endl;
                cout << "   Number in decimal: " << decimal << endl;
                cout << "   Number in hexadecimal: " << hex << endl
                     << endl;
                cout << "\e[0;37m";
            }
            else
            {
                cout << "\e[0;31m";
                cout << "Not a valid binary number...";
                cout << "\e[0;31m";
            }
        }
        else if (secondChoice == "2")
        {
            string characterSet = "01234567";
            string input;
            cout << "\e[0;32m";
            cout << "Enter a octal number: ";
            cout << "\e[0;32m";
            cout << "\e[0;37m";
            cin >> input;
            cout << "\e[0;37m";
            if (validateInput(input, characterSet))
            {
                string decimal = covertInToDecimal(input, 8);
                string binary = convertFromDecimal(decimal, 2);
                string hex = convertFromDecimal(decimal, 16);
                cout << "\e[0;37m";
                cout << "   Number in binary: " << binary << endl;
                cout << "   Number in decimal: " << decimal << endl;
                cout << "   Number in hexadecimal: " << hex << endl
                     << endl;
                     cout << "\e[0;37m";
            }
            else
            {
                cout << "\e[0;31m";
                cout << "Not a valid octal number...";
                cout << "\e[0;31m";
            }
        }
        else if (secondChoice == "3")
        {
            string characterSet = "0123456789";
            string input;
            cout << "\e[0;32m";
            cout << "Enter a decimal number: ";
            cout << "\e[0;32m";
            cout << "\e[0;37m";
            cin >> input;
            cout << "\e[0;37m";
            if (validateInput(input, characterSet))
            {
                string binary = convertFromDecimal(input, 2);
                string octal = convertFromDecimal(input, 8);
                string hex = convertFromDecimal(input, 16);
                cout << "\e[0;37m";
                cout << "   Number in binary: " << binary << endl;
                cout << "   Number in octal: " << octal << endl;
                cout << "   Number in hexadecimal: " << hex << endl
                     << endl;
                cout << "\e[0;37m";
            }
            else
            {
                cout << "\e[0;31m";
                cout << "Not a valid decimal number...";
                cout << "\e[0;31m";
            }
        }
        else if (secondChoice == "4")
        {
            string characterSet = "0123456789ABCDEFabcdef";
            string input;
            cout << "\e[0;32m";
            cout << "Enter a hexadecimal number: ";
            cout << "\e[0;32m";
            cout << "\e[0;37m";
            cin >> input;
            cout << "\e[0;37m";
            if (validateInput(input, characterSet))
            {
                string decimal = covertInToDecimal(input, 16);
                string binary = convertFromDecimal(decimal, 2);
                string octal = convertFromDecimal(decimal, 8);
                cout << "\e[0;37m";
                cout << "   Number in binary: " << binary << endl;
                cout << "   Number in octal: " << octal << endl;
                cout << "   Number in decimal: " << decimal << endl
                     << endl;
                cout << "\e[0;37m";
            }
            else
            {
                cout << "\e[0;31m";
                cout << "Not a valid decimal number...";
                cout << "\e[0;31m";
            }
        }
    }
    else if (optionn == "2")
    {
        string text;
        cout << "\e[0;32m";
        cout << "\n\nEnter text to encrypt: ";
        cout << "\e[0;32m";
        cout << "\e[0;37m";
        cin >> text;
        cout << "\e[0;37m";
        cout << "\e[0;32m";
        cout << "\nSelect the number system for encryption.";
        cout << "\e[0;32m";
        cout << "\e[0;37m";
        cout << "\n\n\t1. Binary Number";
        cout << "\n\t2. Octal Number";
        cout << "\n\t3. Decimal Number";
        cout << "\n\t4. Hexadecimal Number" << endl
             << endl;
        cout << "\e[0;37m";
        cout << "\e[0;32m";
        cout << "Your option: ";
        cout << "\e[0;32m";
        string secondChoice;
        cout << "\e[0;37m";
        cin >> secondChoice;
        cout << "\e[0;37m";
        if (secondChoice == "1")
        {
            cout << "\n    Encrypted text in binary: ";
            cout << encryptText(text, 2) << "\n";
        }
        else if (secondChoice == "2")
        {
            cout << "\n    Encrypted text in octal: ";
            cout << encryptText(text, 8) << "\n";
        }
        else if (secondChoice == "3")
        {
            cout << "\n    Encrypted text in decimal: ";
            cout << encryptText(text, 10) << "\n";
        }
        else if (secondChoice == "4")
        {
            cout << "\n    Encrypted text in hexadecimal: ";
            cout << encryptText(text, 16) << "\n";
        }
    }
    else if (optionn == "3")
    {
        cout << "\e[0;32m";
        cout << "\n\nSelect the number system of encrypted text.\n";
        cout << "\e[0;32m";
        cout << "\e[0;37m";
        cout << "\n\t1. Binary Number";
        cout << "\n\t2. Octal Number";
        cout << "\n\t3. Decimal Number";
        cout << "\n\t4. Hexadecimal Number" << endl
             << endl;
             cout << "\e[0;37m";
             cout << "\e[0;32m";
        cout << "Your option:  ";
        cout << "\e[0;32m";
        string secondChoice;
        cout << "\e[0;37m";
        cin >> secondChoice;
        cout << "\e[0;37m";
        string text;
        cout << "\e[0;32m";
        cout << "\nEnter the encrypted text: ";
        cout << "\e[0;32m";
        cout << "\e[0;37m";
        cin >> text;
        cout << "\e[0;37m";
        if (secondChoice == "1")
        {
            cout << "\n    Decrypted message: "
                 << decryptText(text, 2);
        }
        else if (secondChoice == "2")
        {
            cout << "\n    Decrypted message: " << decryptText(text, 8);
        }
        else if (secondChoice == "3")
        {
            cout << "\n    Decrypted message: " << decryptText(text, 10);
        }
        else if (secondChoice == "4")
        {
            cout << "\n    Decrypted message: "
                 << decryptText(text, 16);
        }
    }
    else if (optionn == "4")
    {
        return 0;
    }
    else
    {
        cout << "\e[0;31m";
        cout << "\nInvlaid input, Please enter a valid option.";
        cout << "\e[0;31m";
        getch();
        goto menu;
    }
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
    int inputLength = stringLength(input);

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
string encryptText(string text, int base)
{
    string encryptedText = "";
    for (int i = 0; i < stringLength(text); i++)
    {
        int asciiValue = text[i];
        string asciiStr = convertIntToString(asciiValue);
        string encodedChar = convertFromDecimal(asciiStr, base);
        encryptedText += encodedChar + " ";
    }
    return encryptedText;
}
string decryptText(string text, int base)
{
    string decryptedText = "";
    string currentChar = "";
    if (base == 2)
    {
        for (int i = 0; i < stringLength(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 7 == 0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar = asciiValue;
                decryptedText += decodedChar;
            }
        }
    }
    else if (base == 8)
    {
        for (int i = 0; i < stringLength(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 8)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar = asciiValue;
                decryptedText += decodedChar;
            }
        }
    }
    else if (base == 10)
    {
        for (int i = 0; i < stringLength(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 10)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar = asciiValue;
                decryptedText += decodedChar;
            }
        }
    }
    else if (base == 16)
    {
        for (int i = 0; i < stringLength(text); i++)
        {
            currentChar += text[i];
            if ((i + 1) % 2 == 0)
            {
                string asciiStr = covertInToDecimal(currentChar, base);
                int asciiValue = convertStringToInt(asciiStr);
                char decodedChar = asciiValue;
                decryptedText += decodedChar;
            }
        }
    }
    return decryptedText;
}
string convertIntToString(long long int number)
{
    string result = "";
    if (number == 0)
    {
        return "0";
    }
    while (number != 0)
    {
        int remainder = number % 10;
        number /= 10;

        char digit = '0' + remainder;
        result = digit + result;
    }
    return result;
}
long long int convertStringToInt(string str)
{
    long long int integer = 0;
    long long int power = 1;
    int strLength = stringLength(str);

    for (int i = strLength - 1; i >= 0; i--)
    {
        int digit = str[i] - '0';
        integer = integer + (digit * power);
        power = power * 10;
    }
    return integer;
}
bool validateInput(string input, string allowedChars)
{
    int inputLen = stringLength(input);
    int allowedLen = stringLength(allowedChars);
    bool isValid = true;
    for (int i = 0; i < inputLen; i++)
    {
        bool charFound = false;

        for (int j = 0; j < allowedLen; j++)
        {
            if (input[i] == allowedChars[j] && input[i] != '\0')
            {
                charFound = true;
                break;
            }
        }
        if (!charFound)
        {
            isValid = false;
        }
    }
    return isValid;
}
string stringReverse(string str)
{
    string result;
    int strLength = stringLength(str);
    int x = strLength - 1;
    for (int i = 0; i < strLength; i++)
    {
        result[x] = str[i];
    }
    return result;
}
int stringLength(string str)
{
    int count;
    for (int i = 0; str[i] != '\0'; i++)
    {
        count++;
    }
    return count;
}