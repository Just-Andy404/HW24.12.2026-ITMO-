using Godot;
using System;

// Интеграционный тест запускается отдельной сценой с настоящей физикой Godot.
public partial class Smoke : Node
{
    private EnemySpawner _spawner;
    private Player _player;
    private Enemy Enemy => _spawner.Active;

    private async System.Threading.Tasks.Task WaitFor(Func<bool> condition)
    {
        for (int i = 0; i < 360; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.PhysicsFrame);
            if (condition()) return;
        }
        throw new Exception($"Timeout: {Enemy.Brain.Current.GetType().Name}, HP={Enemy.Health}, distance={Enemy.Distance}");
    }

    public override async void _Ready()
    {
        try
        {
            _spawner = GetNode<EnemySpawner>("GameField/EnemySpawner");
            _player = _spawner.Player;
            foreach (var key in new[] { Key.Key1, Key.Key2, Key.Key3 })
            {
                _spawner._UnhandledKeyInput(new InputEventKey { Keycode = key, Pressed = true });
                await WaitFor(() => Enemy.Brain.Current is Patrol && Enemy.GlobalPosition != Enemy.Home);
                _player.GlobalPosition = Enemy.GlobalPosition + Vector3.Right * 4;
                await WaitFor(() => Enemy.Brain.Current is Chase);
                await WaitFor(() => Enemy.Brain.Current is Attack);
                await WaitFor(() => _player.Hp == _player.MaxHp - Enemy.Data.Damage);
                for (int i = 0; i < 2; i++)
                    _player._UnhandledKeyInput(new InputEventKey { Keycode = Key.Space, Pressed = true });
                await WaitFor(() => Enemy.Brain.Current is Retreat);
                await WaitFor(() => Enemy.Brain.Current is Recover);
                float before = Enemy.Health;
                Enemy.TakeDamage(Enemy.Data.Hp);
                if (before != Enemy.Health) throw new Exception("Recovery shield failed");
                _player.ResetPlayer();
                await WaitFor(() => Enemy.Brain.Current is Patrol && Enemy.Health == Enemy.Data.Hp);
                GD.Print($"PASS {key} HP={Enemy.Data.Hp}");
            }
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }
}
