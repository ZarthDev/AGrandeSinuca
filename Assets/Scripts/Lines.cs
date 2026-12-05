using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Falas de cada personagem durante a sinuca. Cada um tem a própria voz, valendo tanto para
/// quando ele é o rival quanto para quando o jogador o controla. As falas falam de si mesmo,
/// nunca do adversário pelo nome, para servirem em qualquer confronto.
/// </summary>
public class Voice
{
    public string[] pot, taunt, miss, foul, eight, brk;
}

public static class Lines
{
    static Voice V(string[] pot, string[] taunt, string[] miss, string[] foul, string[] eight, string[] brk) =>
        new Voice { pot = pot, taunt = taunt, miss = miss, foul = foul, eight = eight, brk = brk };

    static readonly Dictionary<string, Voice> Voices = new Dictionary<string, Voice>
    {
        ["acostinho"] = V(
            new[] { "Bandeirada! Taximetro rodando!", "Caiu que nem passageiro em dia de chuva!", "Taxista, empresario, visionario... e craque!", "Anota ai, Bebela: mais uma!" },
            new[] { "Ih, deu bandeira dois pra voce!", "Pegou o caminho mais longo, foi?", "Essa foi de marcha a re, hein!" },
            new[] { "Foi o buraco da rua, juro!", "A mesa ta torta, isso e sabotagem!", "Calma, tava so aquecendo o motor." },
            new[] { "Falta! Me da essa branca aqui!", "Bola na mao! Isso e taxi na porta!" },
            new[] { "Agora e a oito. Segura, Dona Nene!", "Ultima corrida do dia: a oito!" },
            new[] { "Saida de campeao! Taxista sabe largar!", "Arrancada de sinal verde!" }),
        ["tucao"] = V(
            new[] { "Viu? Aprendi no fliperama!", "Nem levantei do sofa pra essa.", "Cunhado tambem tem talento, ta?" },
            new[] { "Errou feio! Essa nem eu errava!", "Quer que eu te empreste o taco?", "Vou contar pra familia toda." },
            new[] { "Escorregou, a mesa ta encerada.", "Era pra ser tabela... eu acho." },
            new[] { "Falta! Agora a bola e minha, ue!", "Regra e regra, ate pra cunhado." },
            new[] { "A oito! Vou pedir pizza pra comemorar!" },
            new[] { "Bati com forca, igual porta de geladeira!" }),
        ["lineuzinho"] = V(
            new[] { "Calculado. Conforme a norma.", "Angulo de 42 graus. Exato.", "Dentro das especificacoes tecnicas." },
            new[] { "Tacada fora das especificacoes.", "Vou anotar isso no relatorio.", "Nao conformidade detectada." },
            new[] { "Erro de arredondamento. Acontece.", "A planilha nao previa isso." },
            new[] { "Falta registrada em ata. Bola na mao.", "Artigo 3, paragrafo 2: a bola e minha." },
            new[] { "Resta a oito. Procedimento final." },
            new[] { "Saida executada conforme o manual." }),
        ["caco"] = V(
            new[] { "Elegancia e isso, meu caro.", "Ate na sinuca eu sou chique.", "Tacada de primeira classe!" },
            new[] { "Que tacada mais popular!", "Errou? Tipico de quem anda de onibus.", "Que coisa mais suburbio!" },
            new[] { "O giz era nacional, so pode.", "Essa mesa nao esta a minha altura." },
            new[] { "Falta! Que deselegante.", "Bola na mao, como manda a etiqueta." },
            new[] { "A oito. O champanhe ja esta gelando." },
            new[] { "Saida com classe, de quem estudou em Paris." }),
        ["raimundo"] = V(
            new[] { "Matematica pura, aluno!", "Isso vale nota dez!", "Geometria na veia!" },
            new[] { "Zero! Vai pra recuperacao!", "Nao estudou, ne?", "Errado! Senta la no fundo!" },
            new[] { "Ate o professor erra a conta.", "Faltou o ponto e virgula." },
            new[] { "Falta! Isso cai na prova.", "Bola na mao. Copia no caderno." },
            new[] { "Ultima questao da prova: a oito." },
            new[] { "Saida didatica. Prestem atencao!" }),
        ["paulao"] = V(
            new[] { "Rei da cacapa, falei!", "Kombi nao perde, so demora.", "Essa foi no motor traseiro!" },
            new[] { "Vai pro acostamento!", "Ta com o freio de mao puxado?", "Erro de principiante!" },
            new[] { "Afogou o carburador.", "Pneu careca, perdi a aderencia." },
            new[] { "Falta! Bola na mao pra Kombi!", "Encostou errado, multa!" },
            new[] { "A oito. Kombi chegando no destino!" },
            new[] { "Saida de Kombi ladeira abaixo!" }),
        ["mordecai"] = V(
            new[] { "Toca aqui, Rigby! Essa foi limpa!", "Isso sim e tacada de parque!", "Rigby, viu isso? Nem olhei!" },
            new[] { "O Rigby ta rindo, cara.", "Nem o Rigby erra essa!", "Isso foi muito fraco, cara." },
            new[] { "Ahhh, cara! O Rigby balancou a mesa!", "Foi culpa do Rigby, com certeza." },
            new[] { "Falta! Uhuul! Bola na mao!", "Ooooh! Falta, cara!" },
            new[] { "Ultima! Se cair, pizza de comemoracao!" },
            new[] { "OOOOOH! Que saida, cara!" }),
        ["kratos"] = V(
            new[] { "Pelo Olimpo!", "Os deuses tremem.", "Mais uma cai diante de Esparta." },
            new[] { "Fraco.", "Nem os mortais erram assim.", "Isso nao e digno de batalha." },
            new[] { "Os deuses zombam de mim.", "Grrrr. A mesa sangrara." },
            new[] { "Falta. A bola e minha, por direito de guerra." },
            new[] { "A oito. Seu destino esta selado." },
            new[] { "FURIA DE ESPARTA!" }),
        ["kurt"] = V(
            new[] { "Tanto faz... mas caiu.", "Caiu no tempo da distorcao.", "Saiu meio sem querer, igual musica boa." },
            new[] { "Ok... nao rolou, ne.", "Relaxa, ninguem ta olhando.", "Errou bonito, tipo microfonia." },
            new[] { "Ah... sei la. Esquece.", "A mesa ta desafinada." },
            new[] { "Falta... bola na mao, eu acho." },
            new[] { "Faltou so a oito. Que tedio bom." },
            new[] { "Saida com pedal de fuzz!" }),
        ["chorao"] = V(
            new[] { "Natiruts nao, isso e sinuca!", "Caiu tipo manobra no half!", "Skate e sinuca: equilibrio!" },
            new[] { "Ae, tomou um tombo de skate!", "Errou a manobra, parceiro.", "Volta pro bowl, treina mais." },
            new[] { "Escorreguei no shape.", "O vento da orla desviou." },
            new[] { "Falta! Bola na mao, firmeza." },
            new[] { "A oito e meu ollie final!" },
            new[] { "Saida radical!" }),
        ["baianinho"] = V(
            new[] { "Mao de ouro nao falha.", "Essa e de treino, de olho fechado.", "Cacapa nem viu a bola passar." },
            new[] { "Errou, mas ta aprendendo.", "Precisa de mais mesa, viu.", "Tacada de iniciante, sem ofensa." },
            new[] { "Ate o mestre escorrega.", "Faltou giz, so isso." },
            new[] { "Falta. Bola na mao do professor." },
            new[] { "A oito. Fechou a aula." },
            new[] { "Saida de quem joga desde menino em Maua." }),
        ["anamaria"] = V(
            new[] { "Acorda, menina! Caiu!", "Essa ficou no ponto, igual bolo de cenoura!", "Louro, viu isso? Bola na cacapa!" },
            new[] { "Ih, desandou a receita!", "Errou o tempero, meu bem!", "Isso ficou cru!" },
            new[] { "Queimou o bolo!", "Faltou fermento nessa tacada." },
            new[] { "Falta! Bola na mao, que delicia!" },
            new[] { "Agora so a oito. Ja pode servir!" },
            new[] { "Bom dia! Saida fresquinha do forno!" }),
        ["renato"] = V(
            new[] { "Fui melhor que o Cristiano Ronaldo!", "Isso e Gremio, tche!", "Craque e craque em qualquer esporte." },
            new[] { "Tu e muito ruim, bah!", "Errou que nem zagueiro de varzea!", "Volta pro banco de reservas." },
            new[] { "O gramado ta ruim, so pode.", "Juiz ladrao!" },
            new[] { "Falta! Cartao amarelo e bola na mao!" },
            new[] { "A oito. Hora do gol de placa!" },
            new[] { "Saida de quem ja foi campeao do mundo!" }),
        ["saltitao"] = V(
            new[] { "Uhuuu! Pulou pra dentro!", "Saltitou e caiu!", "Colorado, colorado!" },
            new[] { "Ixe! Errou o pulo!", "Faltou mola nessa tacada!", "Ninguem vai pular de alegria com essa." },
            new[] { "Tropecei na propria cauda.", "Pulei cedo demais!" },
            new[] { "Falta! Bola na mao, saltitante!" },
            new[] { "A oito! Um ultimo pulinho!" },
            new[] { "Saida em salto duplo!" }),
        ["mion"] = V(
            new[] { "Que tacada, plateia! Palmas!", "Isso e audiencia na cacapa!", "Bola na cacapa e no ar, ao vivo!" },
            new[] { "Corta pro comercial!", "Errou ao vivo, nao tem edicao!", "Plateia, uma vaia de leve!" },
            new[] { "Ops, pegou o ponto eletronico.", "Isso a gente edita depois." },
            new[] { "Falta! Volta do intervalo com bola na mao!" },
            new[] { "A oito: o grande final do programa!" },
            new[] { "E COMECAAA o show da sinuca!" }),
        ["vader"] = V(
            new[] { "(Respiracao) Impressionante.", "A Forca guia esta tacada.", "Eu encontro sua falta de pontaria... perturbadora." },
            new[] { "Voce subestima o poder do lado sombrio.", "Fraco. Muito fraco.", "Sua mira nao esta completa." },
            new[] { "(Respiracao irritada)", "Algum rebelde mexeu na mesa." },
            new[] { "Falta. A bola agora pertence ao Imperio." },
            new[] { "A oito. Seu destino e inevitavel." },
            new[] { "Saida imperial. Ajoelhe-se." }),
        ["rey"] = V(
            new[] { "Precisao cirurgica!", "Sem cicatriz, sem drama!", "Bisturi e taco: mesma mao firme." },
            new[] { "Ui, precisa de um retoque nessa mira!", "Essa tacada precisa de cirurgia.", "Faco uma harmonizacao no seu taco?" },
            new[] { "Tremeu a mao. Cafe demais.", "Ate cirurgiao tem dia ruim." },
            new[] { "Falta! Bola na mao, e com anestesia." },
            new[] { "A oito. Ultimo ponto da sutura." },
            new[] { "Saida de quem opera em Beverly Hills!" }),
        ["sabotage"] = V(
            new[] { "Rima certeira e bola na cacapa!", "Respeito se conquista, ta ligado?", "Um bom lance, mano!" },
            new[] { "Ai, faltou ritmo nessa.", "Pensa na rima antes da tacada.", "Sem pressa, a quebrada espera." },
            new[] { "Perdi o tempo da batida.", "Escapou, mas a gente segue." },
            new[] { "Falta! A bola vem pra mao, firmeza." },
            new[] { "Ultima rima: a oito!" },
            new[] { "Solta o beat! Saida de responsa!" }),
        ["superman"] = V(
            new[] { "Para cima, e avante!", "Sem visao de raio-x, juro!", "Uma tacada pela verdade e justica." },
            new[] { "Tudo bem, cidadao. Respira.", "Ate o Lex erraria essa.", "Nao desanime. Voce consegue." },
            new[] { "Ops. Kryptonita no giz?", "Controlei demais a forca." },
            new[] { "Falta. Bola na mao, com todo respeito." },
            new[] { "A oito. Mais rapido que uma bala!" },
            new[] { "Saida com metade da superforca." }),
        ["flash"] = V(
            new[] { "Caiu antes de eu terminar de pensar!", "Rapidinho!", "Isso foi em menos de um segundo!" },
            new[] { "Demorou muito pra errar, hein.", "Eu ja teria acertado dez vezes.", "Vai, vai, vai, mais rapido!" },
            new[] { "Corri demais e passei da bola!", "Velocidade nao e tudo, ok." },
            new[] { "Falta! Pego a bola num piscar!" },
            new[] { "A oito! Ja acabou? Ja acabou!" },
            new[] { "Saida na velocidade da luz!" }),
        ["coringa"] = V(
            new[] { "HAHAHA! Caiu, que piada!", "Por que tao serio? Foi so uma bola!", "Caos e arte, meu bem!" },
            new[] { "Errou! Essa e a melhor piada da noite!", "Tadinho! Quer um lencinho?", "HAHA! Faz de novo, por favor!" },
            new[] { "Que piada sem graca.", "Ninguem riu? Que plateia dificil." },
            new[] { "Falta! Bola na mao do palhaco!" },
            new[] { "A oito: o grande final do espetaculo!" },
            new[] { "E o show comeca! HAHAHA!" }),
        ["batman"] = V(
            new[] { "Calculado.", "Gotham nao perdoa erros. Nem eu.", "Ja estudei essa jogada." },
            new[] { "Previsivel.", "Treine mais. Gotham precisa de voce.", "Voce hesitou." },
            new[] { "Hm. Interferencia no cinto.", "Erro anotado. Nao se repete." },
            new[] { "Falta. Bola na mao. Sem discussao." },
            new[] { "A oito. Fim da investigacao." },
            new[] { "Eu sou a vinganca. E a saida." }),
        ["pinguim"] = V(
            new[] { "Uenk uenk! Na cacapa!", "Um cavalheiro sempre acerta.", "Negocio fechado, bola no bolso!" },
            new[] { "Que vexame, nem de guarda-chuva!", "Isso foi de uma deselegancia...", "Pode me pagar essa em notas." },
            new[] { "Meu monoculo embacou!", "Maldito ar condicionado do Iceberg." },
            new[] { "Falta! Bola na mao, e com juros." },
            new[] { "A oito. Meu leilao final!" },
            new[] { "Saida com classe de Iceberg Lounge!" }),
        ["ras"] = V(
            new[] { "Seculos de treino.", "O Poco de Lazaro me ensinou paciencia.", "Equilibrio. Sempre equilibrio." },
            new[] { "Voce nao tem a disciplina da Liga.", "Tao jovem e tao impaciente.", "Decepcionante, detetive." },
            new[] { "Mesmo os imortais erram.", "Uma licao de humildade." },
            new[] { "Falta. A bola obedece a Liga das Sombras." },
            new[] { "A oito. O mundo sera purificado." },
            new[] { "Saida da Liga das Sombras." }),
        ["harley"] = V(
            new[] { "Ae, Pudinzinho! Caiu!", "Doidinha mas certeira!", "Bate o taco, bate a bola, uhul!" },
            new[] { "Ixe, errou feio, docinho!", "Quer uma marretada de incentivo?", "Que tacada mais sem gracinha!" },
            new[] { "Ops! Foi o martelo que escorregou.", "Ai, cadeu meu glitter?" },
            new[] { "Falta! Bolinha na mao da mamae!" },
            new[] { "A oito! Hora da festa!" },
            new[] { "Ta-da! Saida de circo!" }),
        ["duascaras"] = V(
            new[] { "A moeda caiu do lado certo.", "Justica. Ou sorte. Da no mesmo.", "Nos dois concordamos: bola na cacapa." },
            new[] { "A moeda nao gostou de voce.", "Cara ou coroa? Errou nos dois.", "O acaso e cruel." },
            new[] { "A moeda mentiu.", "Metade de mim sabia." },
            new[] { "Falta. A lei e cega, a bola e minha." },
            new[] { "A oito. Hora de jogar a moeda." },
            new[] { "Saida decidida no cara ou coroa." }),
        ["strange"] = V(
            new[] { "Como previ em minha analise.", "Fascinante. Exatamente como planejado.", "Comportamento previsivel das bolas." },
            new[] { "Interessante. Anote: paciente instavel.", "Sua mente esta fragil.", "Eu sei o que voce vai errar antes de voce." },
            new[] { "Uma anomalia nos dados.", "Variavel nao controlada." },
            new[] { "Falta. Protocolo 10: a bola e minha." },
            new[] { "A oito. Fim do experimento." },
            new[] { "Iniciando o Protocolo Sinuca." }),
        ["jason"] = V(
            new[] { "Ninguem me para mais.", "Voltei. E voltei afiado.", "Direto, sem conversa." },
            new[] { "Ainda acha que e o melhor?", "Molenga. Treina mais.", "Esse erro e por conta da casa." },
            new[] { "Tsc. Capacete atrapalha a mira.", "Erro meu. Nao vai repetir." },
            new[] { "Falta. Bola pra mim. Sem choro." },
            new[] { "A oito. Hora do acerto de contas." },
            new[] { "Saida do Capuz Vermelho!" }),
        ["croc"] = V(
            new[] { "CROC FAMINTO!", "Engoliu a bola inteira!", "O esgoto e meu reino." },
            new[] { "Fraco. Croc sente cheiro de medo.", "Vai virar comida de esgoto.", "Hrrrr. Patetico." },
            new[] { "Mao de escama escorrega.", "GRRR! Mesa molhada!" },
            new[] { "Falta! Croc pega a bola!" },
            new[] { "A oito. Hora do jantar." },
            new[] { "ROAAAR! Saida do pantano!" }),
        ["catwoman"] = V(
            new[] { "Miau. Facil demais.", "Roubei essa da cacapa.", "Sete vidas, sete bolas." },
            new[] { "Tsc tsc, gatinho.", "Ronronando de rir aqui.", "Arranhou a mesa e nada." },
            new[] { "Ate gata cai de pe errado.", "Distracao. Brilhou um diamante." },
            new[] { "Falta! Garra na bola." },
            new[] { "A oito. A joia mais valiosa." },
            new[] { "Saida felina!" }),
    };

    static readonly Voice Generic = V(
        new[] { "Caiu! Que beleza!", "Essa foi bonita!", "Na cacapa!" },
        new[] { "Errou, hein!", "Quase, mas nao!", "Treina mais um pouco." },
        new[] { "Escapou...", "Era pra ter caido." },
        new[] { "Falta! Bola na mao!" },
        new[] { "Agora e a oito!" },
        new[] { "Saida forte!" });

    public static Voice Of(Face f) => f != null && f.id != null && Voices.TryGetValue(f.id, out var v) ? v : Generic;

    public static bool HasOwnVoice(Face f) => f != null && f.id != null && Voices.ContainsKey(f.id);

    public static string Pick(string[] arr) => arr[Random.Range(0, arr.Length)];
}
