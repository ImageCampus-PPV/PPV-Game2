using ImageCampus.ToolBox.Services;
using System;
using System.Collections;
using UnityEngine;

public class PushSystem : IService
{
    public bool IsPersistance => false;
    private MapGrid MapGrid => ServiceProvider.Instance.GetService<MapGrid>();
    private TurnManager TurnManager => ServiceProvider.Instance.GetService<TurnManager>();
    private CoroutineRunner CoroutineRunner => ServiceProvider.Instance.GetService<CoroutineRunner>();

    private const float PushDuration = 1f;

    public void Execute(Player player, Enemy enemy)
    {
        Vector2Int direction = enemy.CurrentCell.Coordinates - player.CurrentCell.Coordinates;
        direction.x = Mathf.Clamp(direction.x, -1, 1);
        direction.y = Mathf.Clamp(direction.y, -1, 1);

        PushEnemy(enemy, direction, enemy.PushDistance, player);
    }

    private void PushEnemy(Enemy enemy, Vector2Int direction, int distance, Player player)
    {
        enemy.ClearPlan();
        Cell current = enemy.CurrentCell;
        Action onFinish = null;

        for (int i = 0; i < distance; i++)
        {
            Vector2Int next = current.Coordinates + direction;

            if (!IsInsideMap(next))
            {
                Debug.Log($"Target cell is not inside map. Dir: {direction} Next: {next}");
                onFinish = () => TurnManager.ApplyStun(enemy);
                break;
            }

            Cell nextCell = MapGrid.GetCell(next);

            if (!nextCell.IsWalkable)
            {
                onFinish = () => TurnManager.ApplyStun(enemy);
                break;
            }

            if (nextCell.stander is Enemy otherEnemy)
            {
                int remaining = distance - i;
                onFinish = () =>
                {
                    Debug.Log($"Resolving collision with {otherEnemy}");
                    ResolveCollision(enemy, otherEnemy, direction, remaining, player);
                };
                break;
            }

            current = nextCell;
        }

        CoroutineRunner.Run(PushRoutine(enemy, current, onFinish));
    }

    private IEnumerator PushRoutine(Enemy enemy, Cell target, Action onFinish)
    {
        if (target != enemy.CurrentCell)
        {
            Vector3 start = enemy.transform.position;
            Vector3 end = enemy.GetStandPositionForCell(target);

            enemy.StartBeingPushedAnimation();
            float t = 0f;
            while (t < 1f)
            {
                if (enemy == null)
                    yield break;

                t += Time.deltaTime / PushDuration;
                enemy.transform.position = Vector3.Lerp(start, end, Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }

            enemy.MoveInstant(target);
        }

        onFinish?.Invoke();
    }

    private void ResolveCollision(Enemy enemyA, Enemy enemyB, Vector2Int direction, int remainingDistance, Player player)
    {
        if (enemyA.Fortitude > enemyB.Fortitude)
        {
            TurnManager.ApplyStun(enemyB);

            PushEnemy(enemyB, direction, remainingDistance + 1, player);
            MoveForward(enemyA, direction, remainingDistance);
        }
        else if (enemyA.Fortitude < enemyB.Fortitude)
        {
            TurnManager.ApplyStun(enemyA);
        }
        else
        {
            PushEnemy(enemyB, direction, remainingDistance + 1, player);
            MoveForward(enemyA, direction, remainingDistance);
        }
    }

    private void MoveForward(Enemy enemy, Vector2Int direction, int distance)
    {
        Cell current = enemy.CurrentCell;

        for (int i = 0; i < distance; i++)
        {
            Vector2Int next = current.Coordinates + direction;

            if (!IsInsideMap(next))
                break;

            Cell nextCell = MapGrid.GetCell(next);

            if (!nextCell.IsWalkable)
                break;

            if (nextCell.stander != null)
                break;

            current = nextCell;
        }

        enemy.MoveInstant(current);
    }

    private bool IsInsideMap(Vector2Int pos)
    {
        return pos.x >= 0 &&
               pos.y >= 0 &&
               pos.x < MapGrid.Width &&
               pos.y < MapGrid.Height;
    }
}