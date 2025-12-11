# Jogo de Plataforma 2D - Aventura do Cubo

## Descrição do Jogo

Este é um projeto de jogo de plataforma 2D desenvolvido na Unity. O objetivo é controlar um personagem através de níveis, coletando moedas e evitando inimigos. O jogo possui um sistema simples de pontuação e vidas, conforme os requisitos do trabalho.

## Mecânicas Implementadas

O jogo foca nas mecânicas essenciais de um plataforma 2D:

| Mecânica | Descrição |
| :--- | :--- |
| **Movimento** | O personagem pode andar para a esquerda e para a direita. |
| **Pulo** | O personagem pode pular quando está no chão. |
| **Coleta** | Ao tocar em um item coletável, o jogador ganha pontos e o item desaparece. |
| **Dano** | Ao colidir com um inimigo, o jogador perde uma vida. Se as vidas chegarem a zero, o jogo acaba. |
| **HUD** | Um placar simples mostra a pontuação e o número de vidas restantes. |

## Controles

Os controles são os padrões para jogos de plataforma:

| Ação | Tecla |
| :--- | :--- |
| **Mover para Esquerda** | A ou Seta Esquerda |
| **Mover para Direita** | D ou Seta Direita |
| **Pular** | Espaço |

## Instruções de Execução

Para rodar e testar o jogo, você precisará ter o **Unity Hub** e o **Unity Editor** (versão 2022.3 LTS ou superior) instalados.

1.  **Baixar e Descompactar:** Baixe o arquivo compactado do projeto e descompacte-o em uma pasta de sua preferência.
2.  **Abrir no Unity Hub:**
    *   Abra o Unity Hub.
    *   Clique em **"Adicionar"** (ou "Add") e selecione a pasta raiz do projeto que você descompactou.
3.  **Abrir o Projeto:** Clique no projeto recém-adicionado no Unity Hub para abrir o Unity Editor.
4.  **Carregar a Cena:**
    *   No Unity Editor, vá para a janela **Project**.
    *   Navegue até a pasta `Assets/Scenes`.
    *   Dê um clique duplo no arquivo de cena principal (geralmente a cena de demonstração que acompanha o projeto).
5.  **Rodar o Jogo:**
    *   Clique no botão **Play** (o triângulo no centro superior da tela) para iniciar o jogo.
    *   Use os controles listados acima para testar as mecânicas.

## Estrutura do Projeto

O código-fonte principal está na pasta `Assets/Scripts`.

| Arquivo | Função |
| :--- | :--- |
| `PlayerController.cs` | Controla o movimento (andar, pular) e a lógica de colisão com inimigos. |
| `pickup.cs` | Lógica para itens coletáveis (moedas). |
| `EnemyMovement.cs` | Movimento simples do inimigo (vai e volta). |
| `GameManager.cs` | Gerencia a pontuação, o sistema de vidas, o estado de Game Over e a reinicialização da cena. |

**Observação:** O projeto base já contém assets visuais e de áudio. As modificações foram feitas apenas nos scripts C# para simplificar a lógica e atender aos requisitos do trabalho.
