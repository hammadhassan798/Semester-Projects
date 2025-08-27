// let randomnumber=(parseInt(Math.random()*100+1));
// const submit=document.querySelector('#sub');
// const input=document.querySelector('#guessField');
// const previous=document.querySelector('#previous');
// const remaining=document.querySelector('#remaining');
// const lowerhi=document.querySelector('#lowerhi');
// const startover=document.querySelector('.resultParas');
// const p=document.createElement('p');
// let prevGuess=[];
// let newGuess=1;
// let playgame=true;
// if (playgame)
// {
//     submit.addEventListener('click',function(e){
//         e.preventDefault();
//       const  guess=parseInt(input.value);
//         console.log(guess);
//         checkvalid(guess);
//     })
// }
// function displayGuess(guess)
// {
//     input.value='';
//     previous.innerHTML+=`${guess} , `;
//     newGuess++;
//     remaining.innerHTML=`${11-newGuess}`;

// }
// function displayMessage(message){
//     lowerhi.innerHTML=`<h1>${message}</h1>`;

// }
// function endgame(){
//     input.value='';
//     input.setAttribute('disabled','');
//     p.classList.add('button')
//     p.innerHTML=`<h2 id="newgame">start new game </h2>`;
//     startover.appendChild(p);
//     playgame=false;
//     newgame();
// }
// function newgame()
// {
//     const newgamebutton=document.querySelector('#newgame');
//     newgamebutton.addEventListener('click',function (e){
//     randomnumber=parseInt(Math.random()*100+1);
//     prevGuess=[];
//     newGuess=1
//     previous.innerHTML='';
//     remaining.innerHTML=`${11-newGuess}`;
//     input.removeAttribute(`disabled`);
//     startover.removeChild(p);
//     playgame=true;
// })
// }
// function checkvalid(guess){
//     if(isNaN(guess))
//     {
//         alert('please enter a valid number : ');
//     }
//     else if(guess<1){
//         alert('please enter a valid number : ');
//     }
//     else if(guess>100){
//         alert('please enter a valid number : ');

//     }
//     else
//     {
//         prevGuess.push(guess);
//         if(newGuess===11){
//             displayGuess(guess);
//             displayMessage(`Game over ,Random number was ${randomnumber}`);
//             endgame();
//         }
//         else
//         {
//             displayGuess(guess);
//             checkGuess(guess);
//         }
       
//     }

// }
// function checkGuess(guess)
// {
//     if(guess===randomnumber)
//     {
//         displayMessage(`You guessed it right` );
//         endgame();
//     }
//     if(guess>randomnumber)
//         {
//             displayMessage(`You guessed is too high` );
            
//         }
//         if(guess<randomnumber)
//             {
//                 displayMessage(`You guessed is too low`);
            
//          }

// }

// let randomnumber = parseInt(Math.random() * 100 + 1);
// const submit = document.querySelector('#sub');
// const input = document.querySelector('#guessField');
// const previous = document.querySelector('#previous');
// const remaining = document.querySelector('#remaining');
// const lowerhi = document.querySelector('#lowerhi');
// const startover = document.querySelector('.resultParas');
// const p = document.createElement('p');
// let prevGuess = [];
// let newGuess = 0;
// let playgame = true;

// if (playgame) {
//     submit.addEventListener('click', function(e) {
//         e.preventDefault();
//         const guess = parseInt(input.value);
//         console.log(guess);
//         checkValid(guess);
//     });
// }

// function displayGuess(guess) {
//     input.value = '';
//     previous.innerHTML += `${guess}, `;
//     newGuess++;
//     remaining.innerHTML = `${11 - newGuess}`;
// }

// function displayMessage(message) {
//     lowerhi.innerHTML = `<h1>${message}</h1>`;
// }

// function endgame() {
//     input.value = '';
//     input.setAttribute('disabled', '');
//     p.classList.add('button');
//     p.innerHTML = `<h2 id="newgame">Start New Game</h2>`;
//     startover.appendChild(p);
//     playgame = false;
//     document.querySelector('#newgame').addEventListener('click', newgame);
// }

// function newgame() {
//     randomnumber = parseInt(Math.random() * 100 + 1);
//     prevGuess = [];
//     newGuess = 0;
//     previous.innerHTML = '';
//     remaining.innerHTML = `10`;
//     lowerhi.innerHTML = '';
//     input.removeAttribute('disabled');
//     startover.removeChild(p);
//     playgame = true;
// }

// function checkValid(guess) {
//     if (isNaN(guess) || guess < 1 || guess > 100) {
//         alert('Please enter a valid number between 1 and 100.');
//     } else {
//         prevGuess.push(guess);
//         if (newGuess === 10) {
//             displayGuess(guess);
//             displayMessage(`Game over, the correct number was ${randomnumber}`);
//             endgame();
//         } else {
//             displayGuess(guess);
//             checkGuess(guess);
//         }
//     }
// }

// function checkGuess(guess) {
//     if (guess === randomnumber) {
//         displayMessage(`Congratulations! You guessed it right.`);
//         endgame();
//     } else if (guess > randomnumber) {
//         displayMessage(`Your guess is too high.`);
//     } else {
//         displayMessage(`Your guess is too low.`);
//     }
// }

// let randomnumber = parseInt(Math.random() * 100 + 1);
// console.log("Random number to guess:", randomnumber); // Debugging purposes
// const submit = document.querySelector('#sub');
// const input = document.querySelector('#guessField');
// const previous = document.querySelector('#previous');
// const remaining = document.querySelector('#remaining');
// const lowerhi = document.querySelector('#lowerhi');
// const startover = document.querySelector('.resultParas');
// const p = document.createElement('p');
// let prevGuess = [];
// let newGuess = 0;
// let playgame = true;

// submit.addEventListener('click', function(e) {
//     e.preventDefault();
//     if (playgame) {
//         const guess = parseInt(input.value);
//         if (!isNaN(guess)) {
//             checkValid(guess);
//         } else {
//             alert("Please enter a valid number.");
//         }
//     }
// });

// function displayGuess(guess) {
//     input.value = '';
//     previous.innerHTML += `${guess}, `;
//     newGuess++;
//     remaining.innerHTML = `Guesses Remaining: ${10 - newGuess}`;
// }

// function displayMessage(message) {
//     lowerhi.innerHTML = `<h2>${message}</h2>`;
// }

// function endgame() {
//     input.value = '';
//     input.setAttribute('disabled', 'true');
//     p.classList.add('button');
//     p.innerHTML = `<h2 id="newgame">Start New Game</h2>`;
//     startover.appendChild(p);
//     playgame = false;

//     document.querySelector('#newgame').addEventListener('click', newgame);
// }

// function newgame() {
//     randomnumber = parseInt(Math.random() * 100 + 1);
//     prevGuess = [];
//     newGuess = 0;
//     previous.innerHTML = '';
//     remaining.innerHTML = 'Guesses Remaining: 10';
//     lowerhi.innerHTML = '';
//     input.removeAttribute('disabled');
//     startover.removeChild(p);
//     playgame = true;
// }

// function checkValid(guess) {
//     if (guess < 1 || guess > 100) {
//         alert('Please enter a number between 1 and 100.');
//     } else {
//         prevGuess.push(guess);
//         displayGuess(guess);

//         if (guess === randomnumber) {
//             displayMessage('Congratulations! You guessed it right.');
//             endgame();
//         } else if (newGuess >= 10) {
//             displayMessage(`Game over! The correct number was ${randomnumber}.`);
//             endgame();
//         } else if (guess > randomnumber) {
//             displayMessage('Your guess is too high.');
//         } else {
//             displayMessage('Your guess is too low.');
//         }
//     }
// }
let randomNumber=parseInt(Math.random()*10+1);
const userInput=document.querySelector('#guessFeild');
const submit=document.querySelector('#sub');
const previousGuess=document.querySelector('.guess');
const remaining=document.querySelector('.lastResult');
const lowerhi=document.querySelector('.lowerhi');
const startover=document.querySelector('.resultParas');
const p=document.createElement('p');
let prevGuess=[];
let numGuess=1;
let playGame=true;
if(playGame)
{
    submit.addEventListener('click',function(e){
        e.preventDefault();
       const guess=parseInt(userInput.value) ;
       console.log(guess);
       validGuess(guess);
       
    })
}
function validGuess(guess){
    if (isNaN(guess))
    {
        alert('please enter a valid number ');
    }
    if(guess<1){
        alert('please enter a valid number ');
    }
    if(guess>100){
        alert('please enter a valid number ');
    }
    else{
    prevGuess.push(guess);
    if(numGuess===11){
        displayMessage(`Game over ,Random number was ${randomNumber}`);
        endgame();
    }
    else{
        displayGuess(guess);
        checkGuess(guess);
    }
    }
}
function checkGuess(guess){
    if(guess===randomNumber)
    {
        displayMessage(`you gues it right : ${randomNumber}`);
        endgame();
    }
    else if(guess<randomNumber){
        displayMessage('Number is too low');
    }
    else if(guess>randomNumber){
        displayMessage('Number is tooo high ');
    }
}
function displayGuess(guess){
    userInput.value='';
    previousGuess.innerHTML+=`${guess}, `;
    numGuess++;
    remaining.innerHTML=`${11-numGuess}`;
}
function displayMessage(message){
    lowerhi.innerHTML=`<h2>${message}</h2>`;
}
function endgame(){
    userInput.value='';
    userInput.setAttribute(`disabled`,'');
    p.classList.add(`button`);
    p.innerHTML=`<h2 id="newGame">start a new game</h2>`;
    startover.appendChild(p);
    playGame=false;
    newGame();
}
function newGame(){
    const newgamebutton=document.querySelector(`#newGame`);
    newgamebutton.addEventListener('click',function(e){
        randomNumber=parseInt(Math.random()*10+1);
        prevGuess=[];
        numGuess=1;
        previousGuess.innerHTML=` `;
        remaining.innerHTML=`${11-numGuess}`;
        userInput.removeAttribute('disabled','');
        startover.removeChild(p);
        playGame=true;
    })
}