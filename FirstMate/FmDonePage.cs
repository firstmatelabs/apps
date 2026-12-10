// Copyright (c) 2026 First Mate Labs LLC
// SPDX-License-Identifier: GPL-3.0-only. See LICENSE and NOTICE.md at the top of the repository.
namespace LabMate;

sealed partial class MainForm
{
    const string FmDonePage = """
        <!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>First Mate</title>
        <style>body{margin:0;min-height:100vh;display:grid;place-items:center;background:#0F0C07;color:#F5EEE0;font:500 20px/1.45 Inter,Segoe UI,sans-serif}main{max-width:600px;padding:32px}.l{display:flex;align-items:center;gap:16px;font-weight:700;font-size:34px;letter-spacing:-.02em}h1{margin:34px 0 16px;font-size:54px;line-height:1.02;letter-spacing:-.03em;color:#F0C35A;overflow-wrap:anywhere}p{margin:0;text-wrap:balance}</style>
        <main><div class="l"><svg width="60" height="60" viewBox="2 2 252 252"><rect x="13" y="13" width="230" height="230" rx="60" fill="#120E08" stroke="#E8B84A" stroke-width="22"/><path d="M74 183V74h108" fill="none" stroke="#E8B84A" stroke-width="23" stroke-linecap="round" stroke-linejoin="round"/><path d="M104 103L188 139L104 175L121 139Z" fill="#F5EEE0" stroke="#F5EEE0" stroke-width="8" stroke-linejoin="round"/></svg>First Mate</div>{words}</main></html>
        """;
}
