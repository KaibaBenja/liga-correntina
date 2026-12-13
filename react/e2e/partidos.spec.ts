import { expect, test } from '@playwright/test'

test('HU-1 muestra las tarjetas de partidos con marcador y ganador destacado', async ({ page }) => {
  await page.goto('/')

  await expect(page.getByRole('article')).toHaveCount(12)
  const tarjeta = page.getByRole('article', { name: 'Camba Cuá FC contra River Plate' })
  await expect(tarjeta).toContainText('Fecha 1')
  await expect(tarjeta).toContainText('2 - 1')
  await expect(tarjeta).toContainText('Ganó Camba Cuá FC')
  await expect(tarjeta.getByRole('strong')).toHaveText('Camba Cuá FC')
})
