import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent implements OnInit {

  ngOnInit(): void {
    setTimeout(() => {
      console.info('iniciando TTS');

      const textToSpeech = new SpeechSynthesisUtterance('Você tem uma nova mensagem de voz');

      textToSpeech.lang = "pt-BR";
      textToSpeech.rate = 1;

      window.speechSynthesis.speak(textToSpeech);

      setTimeout(() => {
        console.info('iniciando TTS 2');

        const textToSpeech = new SpeechSynthesisUtterance('Seu credito foi aprovado');

        textToSpeech.lang = "pt-BR";
        textToSpeech.rate = 2;

        window.speechSynthesis.speak(textToSpeech);
      }, 1000);
    }, 1000);
  }
}
