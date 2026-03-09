using Microsoft.AspNetCore.Mvc;
using Pig.Extensions;
using Pig.Models;

namespace Pig.Controllers
{
    public class HomeController : Controller
    {
        private const string GameKey = "PigGame";

        public IActionResult Index()
        {
            var game = HttpContext.Session.GetObject<PigGame>(GameKey);

            if (game == null)
            {
                game = new PigGame();
                game.NewGame();
                HttpContext.Session.SetObject(GameKey, game);
            }

            return View(game);
        }

        [HttpPost]
        public IActionResult NewGame()
        {
            var game = new PigGame();
            game.NewGame();

            HttpContext.Session.SetObject(GameKey, game);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Roll()
        {
            var game = HttpContext.Session.GetObject<PigGame>(GameKey) ?? new PigGame();
            if (game.Player1Score == 0 && game.Player2Score == 0 && game.Die == 0 && game.TurnTotal == 0 && game.CurrentPlayer == 1 && string.IsNullOrEmpty(game.Winner))
            {
                game.NewGame();
            }

            if (!game.GameOver)
            {
                Random rand = new Random();
                int roll = rand.Next(1, 7);
                game.Die = roll;

                if (roll == 1)
                {
                    game.TurnTotal = 0;
                    game.SwitchTurn();
                }
                else
                {
                    game.TurnTotal += roll;
                }
            }

            HttpContext.Session.SetObject(GameKey, game);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Hold()
        {
            var game = HttpContext.Session.GetObject<PigGame>(GameKey) ?? new PigGame();

            if (!game.GameOver)
            {
                if (game.CurrentPlayer == 1)
                {
                    game.Player1Score += game.TurnTotal;
                    if (game.Player1Score >= 20)
                    {
                        game.GameOver = true;
                        game.Winner = "Player 1";
                    }
                    else
                    {
                        game.SwitchTurn();
                    }
                }
                else
                {
                    game.Player2Score += game.TurnTotal;
                    if (game.Player2Score >= 20)
                    {
                        game.GameOver = true;
                        game.Winner = "Player 2";
                    }
                    else
                    {
                        game.SwitchTurn();
                    }
                }
            }

            HttpContext.Session.SetObject(GameKey, game);
            return RedirectToAction("Index");
        }
    }
}